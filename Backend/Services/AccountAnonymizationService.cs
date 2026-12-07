using Npgsql;

namespace Stage.Backend.Services;

internal sealed class AccountAnonymizationService(
    NpgsqlDataSource dataSource,
    ILogger<AccountAnonymizationService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await AnonymizeDueAccountsAsync(stoppingToken);
            }
            catch (NpgsqlException exception)
            {
                logger.LogError(exception, "Failed to anonymize accounts whose deletion period expired.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
        }
    }

    private async Task AnonymizeDueAccountsAsync(CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(
            """
            WITH due_accounts AS MATERIALIZED (
                SELECT MATRICULE_UTILISATEUR
                FROM UTILISATEUR
                WHERE DATE_SUPPRESSION_DEMANDEE <= CURRENT_TIMESTAMP - INTERVAL '30 days'
                  AND DATE_SUPPRESSION_EFFECTIVE IS NULL
                FOR UPDATE SKIP LOCKED
            ),
            anonymized_accounts AS (
                UPDATE UTILISATEUR u
                SET LOGIN = 'deleted-' || u.MATRICULE_UTILISATEUR || '-'
                        || left(gen_random_uuid()::text, 16),
                    MOT_DE_PASSE_HASH = 'account-anonymized',
                    NOM = 'Compte supprimé',
                    PRENOM = NULL,
                    EMAIL = NULL,
                    TELEPHONE = NULL,
                    EST_ACTIF = FALSE,
                    NB_ECHECS_CONNEXION = 0,
                    DATE_SUPPRESSION_EFFECTIVE = CURRENT_TIMESTAMP
                FROM due_accounts due
                WHERE u.MATRICULE_UTILISATEUR = due.MATRICULE_UTILISATEUR
                RETURNING u.MATRICULE_UTILISATEUR
            ),
            removed_roles AS (
                DELETE FROM POSSEDER_ROLE ur
                USING anonymized_accounts deleted
                WHERE ur.MATRICULE_UTILISATEUR = deleted.MATRICULE_UTILISATEUR
                RETURNING ur.MATRICULE_UTILISATEUR
            ),
            removed_sessions AS (
                DELETE FROM SESSION_API session
                USING anonymized_accounts deleted
                WHERE session.MATRICULE_UTILISATEUR = deleted.MATRICULE_UTILISATEUR
                RETURNING session.MATRICULE_UTILISATEUR
            )
            SELECT COUNT(*) FROM anonymized_accounts
            """, connection);
        var count = (long)(await command.ExecuteScalarAsync(cancellationToken) ?? 0L);
        if (count > 0)
        {
            logger.LogInformation("Anonymized {AccountCount} expired account deletion request(s).", count);
        }
    }
}
