using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Stage.Services;

public sealed class AuthenticationApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly HttpClient _httpClient;

    public AuthenticationApiClient()
    {
        var configuredAddress = Environment.GetEnvironmentVariable("APP_GESTION_FINANCE_API_URL");
        var address = string.IsNullOrWhiteSpace(configuredAddress)
            ? "http://localhost:5080/"
            : configuredAddress;

        if (!Uri.TryCreate(address, UriKind.Absolute, out var baseAddress)
            || (baseAddress.Scheme != Uri.UriSchemeHttp && baseAddress.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "APP_GESTION_FINANCE_API_URL doit être une URL HTTP ou HTTPS valide.");
        }

        if (baseAddress.Scheme == Uri.UriSchemeHttp && !baseAddress.IsLoopback)
        {
            throw new InvalidOperationException(
                "L’API distante doit utiliser HTTPS. HTTP est autorisé uniquement pour une API locale.");
        }

        _httpClient = new HttpClient { BaseAddress = EnsureTrailingSlash(baseAddress) };
    }

    public async Task<SessionResponse> LoginAsync(
        string login,
        string password,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/login",
            new LoginRequest(login, password),
            JsonOptions,
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken, authenticatedRequest: true);

        var session = await response.Content.ReadFromJsonAsync<SessionResponse>(JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("L’API n’a pas retourné de session de connexion.");
        if (string.IsNullOrWhiteSpace(session.AccessToken)
            || !string.Equals(session.TokenType, "Bearer", StringComparison.OrdinalIgnoreCase)
            || session.User is null)
        {
            throw new InvalidDataException("La session retournée par l’API est invalide.");
        }

        return session;
    }

    public async Task<RegistrationResponse> RegisterAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/auth/register",
            request,
            JsonOptions,
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync<RegistrationResponse>(JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("L’API n’a pas confirmé la création du compte.");
    }

    public async Task<IReadOnlyList<RoleAccount>> GetRegistrationRolesAsync(
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync(
            "api/auth/registration-roles",
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<RoleAccount>>(
                JsonOptions,
                cancellationToken)
            ?? throw new InvalidDataException("L’API n’a pas retourné la liste des rôles demandables.");
    }

    public async Task LogoutAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/auth/logout");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken, authenticatedRequest: true);
    }

    public Task<UserAccount> GetCurrentUserAsync(
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Get, "api/users/me", accessToken, null, cancellationToken);

    public Task ChangeOwnPasswordAsync(
        ChangePasswordRequest request,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedNoContentAsync(
            HttpMethod.Put, "api/users/me/password", accessToken, request, cancellationToken);

    public Task<UserAccount> RequestOwnAccountDeletionAsync(
        string password,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Post,
            "api/users/me/deletion-request",
            accessToken,
            new RequestAccountDeletionRequest(password),
            cancellationToken);

    public Task<IReadOnlyList<UserAccount>> GetUsersAsync(
        string accessToken,
        string? search = null,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<IReadOnlyList<UserAccount>>(
            HttpMethod.Get,
            string.IsNullOrWhiteSpace(search)
                ? "api/users"
                : $"api/users?search={Uri.EscapeDataString(search.Trim())}",
            accessToken,
            null,
            cancellationToken);

    public Task<IReadOnlyList<RoleAccount>> GetRolesAsync(
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<IReadOnlyList<RoleAccount>>(
            HttpMethod.Get, "api/roles", accessToken, null, cancellationToken);

    public Task<IReadOnlyList<PermissionAccount>> GetPermissionsAsync(
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<IReadOnlyList<PermissionAccount>>(
            HttpMethod.Get, "api/roles/permissions", accessToken, null, cancellationToken);

    public Task<IReadOnlyList<AccountingExercise>> GetAccountingExercisesAsync(
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<IReadOnlyList<AccountingExercise>>(
            HttpMethod.Get, "api/accounting/exercises", accessToken, null, cancellationToken);

    public Task<AccountingExercise> CreateAccountingExerciseAsync(
        CreateAccountingExerciseRequest request,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<AccountingExercise>(
            HttpMethod.Post, "api/accounting/exercises", accessToken, request, cancellationToken);

    public Task<AccountingExercise> CloseAccountingExerciseAsync(
        int exerciseId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<AccountingExercise>(
            HttpMethod.Post, $"api/accounting/exercises/{exerciseId}/close", accessToken, null, cancellationToken);

    public Task<AccountingExercise> LockAccountingExerciseAsync(
        int exerciseId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<AccountingExercise>(
            HttpMethod.Post, $"api/accounting/exercises/{exerciseId}/lock", accessToken, null, cancellationToken);

    public Task<AccountingExercise> ClosePastAccountingPeriodsAsync(
        int exerciseId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<AccountingExercise>(
            HttpMethod.Post,
            $"api/accounting/exercises/{exerciseId}/periods/close-past",
            accessToken,
            null,
            cancellationToken);

    public Task<AccountingExercise> SetAccountingPeriodStatusAsync(
        int exerciseId,
        int periodId,
        bool isOpen,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<AccountingExercise>(
            HttpMethod.Patch,
            $"api/accounting/exercises/{exerciseId}/periods/{periodId}",
            accessToken,
            new SetAccountingPeriodStatusRequest(isOpen),
            cancellationToken);

    public Task<RoleAccount> SaveRoleAsync(
        RoleSaveRequest role,
        int? roleId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<RoleAccount>(
            roleId is null ? HttpMethod.Post : HttpMethod.Put,
            roleId is null ? "api/roles" : $"api/roles/{roleId}",
            accessToken,
            role,
            cancellationToken);

    public async Task DeleteRoleAsync(
        int roleId,
        string accessToken,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"api/roles/{roleId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken, authenticatedRequest: true);
    }

    public Task<UserAccount> SetUserStatusAsync(
        int userId,
        bool isActive,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Patch,
            $"api/users/{userId}/status",
            accessToken,
            new SetUserStatusRequest(isActive),
            cancellationToken);

    public Task ResetUserPasswordAsync(
        int userId,
        ResetPasswordRequest request,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedNoContentAsync(
            HttpMethod.Put, $"api/users/{userId}/password", accessToken, request, cancellationToken);

    public Task<UserAccount> RequestUserDeletionAsync(
        int userId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Post,
            $"api/users/{userId}/deletion-request",
            accessToken,
            null,
            cancellationToken);

    public Task<UserAccount> ActivateUserAsync(
        int userId,
        ActivateUserRequest request,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Post,
            $"api/users/{userId}/activate",
            accessToken,
            request,
            cancellationToken);

    public Task<UserAccount> UnlockUserAsync(
        int userId,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Post, $"api/users/{userId}/unlock", accessToken, null, cancellationToken);

    public Task<UserAccount> AssignUserRolesAsync(
        int userId,
        IReadOnlyList<int> roleIds,
        string accessToken,
        CancellationToken cancellationToken = default) =>
        SendAuthorizedAsync<UserAccount>(
            HttpMethod.Put,
            $"api/users/{userId}/roles",
            accessToken,
            new AssignRolesRequest(roleIds),
            cancellationToken);

    private async Task<TResponse> SendAuthorizedAsync<TResponse>(
        HttpMethod method,
        string path,
        string accessToken,
        object? body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken, authenticatedRequest: true);
        return await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken)
            ?? throw new InvalidDataException("L’API a retourné une réponse vide ou invalide.");
    }

    private async Task SendAuthorizedNoContentAsync(
        HttpMethod method,
        string path,
        string accessToken,
        object body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path)
        {
            Content = JsonContent.Create(body, body.GetType(), options: JsonOptions)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken, authenticatedRequest: true);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken,
        bool authenticatedRequest = false)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = response.StatusCode switch
        {
            HttpStatusCode.Unauthorized => authenticatedRequest
                ? "Votre session a expiré ou n’est plus valide. Reconnectez-vous."
                : "Identifiant ou mot de passe incorrect, ou compte inactif ou verrouillé.",
            HttpStatusCode.Conflict => await ReadProblemMessageAsync(response, cancellationToken),
            HttpStatusCode.Forbidden =>
                "Votre compte ne dispose pas des autorisations nécessaires pour cette requête.",
            (HttpStatusCode)429 =>
                "Trop de tentatives. Veuillez patienter avant de réessayer.",
            _ => await ReadProblemMessageAsync(response, cancellationToken)
        };

        throw new AuthenticationApiException(response.StatusCode, message);
    }

    private static async Task<string> ReadProblemMessageAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var document = JsonDocument.Parse(body);
                if (document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("detail", out var detail)
                    && detail.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(detail.GetString()))
                {
                    return detail.GetString()!;
                }

                if (document.RootElement.ValueKind == JsonValueKind.Object
                    && document.RootElement.TryGetProperty("title", out var title)
                    && title.ValueKind == JsonValueKind.String
                    && !string.IsNullOrWhiteSpace(title.GetString()))
                {
                    return title.GetString()!;
                }
            }
            catch (JsonException)
            {
                // Use the status-based message below when the server response is not problem JSON.
            }
        }

        return response.StatusCode == HttpStatusCode.BadRequest
            ? "Les informations fournies sont invalides. Vérifiez les champs et réessayez."
            : $"La requête a échoué (HTTP {(int)response.StatusCode}).";
    }

    private static Uri EnsureTrailingSlash(Uri address)
    {
        if (address.AbsolutePath.EndsWith("/", StringComparison.Ordinal))
        {
            return address;
        }

        var builder = new UriBuilder(address) { Path = address.AbsolutePath + "/" };
        return builder.Uri;
    }

    public sealed record LoginRequest(string Login, string Password);

    public sealed record CreateUserRequest(
        string Login,
        string Name,
        string? FirstName,
        string? Email,
        string? Phone,
        string Password,
        int RoleId);

    public sealed record SessionResponse(
        string AccessToken,
        string TokenType,
        DateTimeOffset ExpiresAt,
        AuthenticatedUser User);

    public sealed record AuthenticatedUser(
        int Id,
        string Login,
        string Name,
        string? FirstName,
        IReadOnlyList<string>? Roles,
        IReadOnlyList<string>? Permissions);

    public sealed record RegistrationResponse(int Id, string Login, string Status);

    public sealed record UserAccount(
        int Id,
        string Login,
        string Name,
        string? FirstName,
        string? Email,
        string? Phone,
        bool IsActive,
        int FailedLoginAttempts,
        bool IsLocked,
        DateTimeOffset CreatedAt,
        DateTimeOffset? LastLoginAt,
        IReadOnlyList<string> Roles,
        IReadOnlyList<string>? Permissions = null,
        DateTimeOffset? DeletionRequestedAt = null,
        DateTimeOffset? DeletionScheduledFor = null,
        DateTimeOffset? AnonymizedAt = null)
    {
        public string FullName => string.Join(" ", new[] { FirstName, Name }
            .Where(value => !string.IsNullOrWhiteSpace(value)));

        public string StatusLabel => AnonymizedAt is not null
            ? "Compte anonymisé"
            : DeletionRequestedAt is not null
                ? "Suppression programmée"
                : IsLocked ? "Verrouillé" : IsActive ? "Actif" : "En attente / inactif";

        public bool CanActivate => !IsActive && DeletionRequestedAt is null && AnonymizedAt is null;

        public bool CanDeactivate => IsActive;

        public bool CanUnlock => IsLocked;

        public bool CanRequestDeletion => DeletionRequestedAt is null && AnonymizedAt is null;

        public bool CanResetPassword =>
            DeletionRequestedAt is null && AnonymizedAt is null;

        public string DeletionDueLabel => DeletionScheduledFor?.ToLocalTime().ToString("g")
            ?? string.Empty;

        public string RoleLabels => Roles.Count == 0 ? "Aucun rôle" : string.Join(", ", Roles);
    }

    public sealed record RoleAccount(
        int Id,
        string Code,
        string? Label,
        string? Description,
        IReadOnlyList<string>? PermissionCodes = null,
        int AssignedUserCount = 0,
        bool IsSystem = false)
    {
        public bool CanDelete => !IsSystem && AssignedUserCount == 0;
    }

    public sealed record CreateAccountingExerciseRequest(
        string Code,
        string? Label,
        DateOnly StartDate,
        DateOnly EndDate,
        bool IsActive = true);

    public sealed record SetAccountingPeriodStatusRequest(bool IsOpen);

    public sealed record AccountingExercise(
        int Id,
        string Code,
        string? Label,
        DateOnly StartDate,
        DateOnly EndDate,
        string Status,
        DateTimeOffset? LockedAt,
        string? LockedBy,
        int ProvisionalEntryCount,
        IReadOnlyList<AccountingPeriod> Periods)
    {
        public string DisplayLabel => string.IsNullOrWhiteSpace(Label) ? Code : $"{Code} — {Label}";

        public string StartDateLabel => StartDate.ToString("dd/MM/yyyy");

        public string EndDateLabel => EndDate.ToString("dd/MM/yyyy");

        public string StatusLabel => Status switch
        {
            "OUVERT" => "Ouvert",
            "CLOTURE" => "Clôturé",
            "VERROUILLE" => "Verrouillé",
            _ => Status
        };
    }

    public sealed record AccountingPeriod(
        int Id,
        int Number,
        DateOnly StartDate,
        DateOnly EndDate,
        string Status,
        int EntryCount,
        int ProvisionalEntryCount)
    {
        public string MonthLabel
        {
            get
            {
                var culture = System.Globalization.CultureInfo.GetCultureInfo("fr-FR");
                return culture.TextInfo.ToTitleCase(StartDate.ToString("MMMM yyyy", culture));
            }
        }

        public string StartDateLabel => StartDate.ToString("dd/MM/yyyy");

        public string EndDateLabel => EndDate.ToString("dd/MM/yyyy");

        public string StatusLabel => Status;

        public string ToggleLabel => Status == "OUVERTE" ? "Fermer" : "Rouvrir";

        public bool IsOpen => Status == "OUVERTE";
    }

    public sealed record PermissionAccount(string Code, string Module, string Action, string Label);

    public sealed record RoleSaveRequest(
        string Code,
        string Label,
        string? Description,
        IReadOnlyList<string> PermissionCodes);

    public sealed record ChangePasswordRequest(
        string CurrentPassword,
        string NewPassword,
        string NewPasswordConfirmation);

    public sealed record ResetPasswordRequest(
        string NewPassword,
        string NewPasswordConfirmation);

    public sealed record RequestAccountDeletionRequest(string Password);

    public sealed record ActivateUserRequest(
        string Login,
        string Name,
        string? FirstName,
        string? Email,
        string? Phone,
        IReadOnlyList<int> RoleIds);

    private sealed record SetUserStatusRequest(bool IsActive);

    private sealed record AssignRolesRequest(IReadOnlyList<int> RoleIds);
}

public sealed class AuthenticationApiException(HttpStatusCode statusCode, string message)
    : Exception(message)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
}
