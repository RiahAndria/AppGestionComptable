namespace Stage.Backend.Services;

internal static class RoleCatalog
{
    public static readonly string[] RegistrationRoleCodes =
    [
        "CHEF_COMPTABLE",
        "COMPTABLE",
        "AGENT_FACTURATION",
        "TRESORIER",
        "DIRECTION",
        "AUDITEUR"
    ];

    public static bool CanRequestAtRegistration(string roleCode) =>
        RegistrationRoleCodes.Contains(roleCode, StringComparer.Ordinal);
}
