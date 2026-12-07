using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stage.Services;

namespace Stage.ViewModels;

public enum AdminPage
{
    Structure,
    UsersRoles,
    Audit,
    FiscalPeriods,
    Numbering,
    TaxesPayments
}

public partial class AdminPageViewModel : ViewModelBase
{
    private readonly AuthenticationApiClient? _authenticationApiClient;
    private readonly string? _accessToken;
    private readonly HashSet<string> _roleCodes;
    private readonly IReadOnlyCollection<string>? _permissionCodes;
    private readonly int? _currentUserId;
    private readonly Func<Task>? _logoutAfterPasswordReset;
    private readonly Func<Task>? _logoutAfterAccountDeletion;

    [ObservableProperty]
    private string _selectedTab = "users";

    [ObservableProperty]
    private string _selectedSettingsTab = "taxes";

    [ObservableProperty]
    private string _dialogKind = string.Empty;

    [ObservableProperty]
    private ObservableCollection<AuthenticationApiClient.UserAccount> _users = [];

    [ObservableProperty]
    private ObservableCollection<AuthenticationApiClient.RoleAccount> _roles = [];

    [ObservableProperty]
    private ObservableCollection<RoleOption> _roleOptions = [];

    [ObservableProperty]
    private ObservableCollection<PermissionOption> _permissionOptions = [];

    [ObservableProperty]
    private AuthenticationApiClient.RoleAccount? _editingRole;

    [ObservableProperty]
    private string _roleCode = string.Empty;

    [ObservableProperty]
    private string _roleLabel = string.Empty;

    [ObservableProperty]
    private string _roleDescription = string.Empty;

    [ObservableProperty]
    private string _adminNewPassword = string.Empty;

    [ObservableProperty]
    private string _adminNewPasswordConfirmation = string.Empty;

    [ObservableProperty]
    private AuthenticationApiClient.RoleAccount? _rolePendingDelete;

    [ObservableProperty]
    private AuthenticationApiClient.UserAccount? _selectedUser;

    [ObservableProperty]
    private AuthenticationApiClient.UserAccount? _selectedRoleUser;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;

    [ObservableProperty]
    private string _usersErrorMessage = string.Empty;

    [ObservableProperty]
    private string _rolesErrorMessage = string.Empty;

    [ObservableProperty]
    private string _usersLoadSummary = string.Empty;

    [ObservableProperty]
    private string _userSearchText = string.Empty;

    [ObservableProperty]
    private string _editLogin = string.Empty;

    [ObservableProperty]
    private string _editName = string.Empty;

    [ObservableProperty]
    private string _editFirstName = string.Empty;

    [ObservableProperty]
    private string _editEmail = string.Empty;

    [ObservableProperty]
    private string _editPhone = string.Empty;

    [ObservableProperty]
    private RoleOption? _selectedActivationRole;

    public AdminPageViewModel(
        AdminPage page,
        AuthenticationApiClient? authenticationApiClient = null,
        string? accessToken = null,
        IEnumerable<string>? roleCodes = null,
        IReadOnlyCollection<string>? permissionCodes = null,
        int? currentUserId = null,
        Func<Task>? logoutAfterPasswordReset = null,
        Func<Task>? logoutAfterAccountDeletion = null)
        : base(GetTitle(page), GetDescription(page))
    {
        Page = page;
        _authenticationApiClient = authenticationApiClient;
        _accessToken = accessToken;
        _roleCodes = new HashSet<string>(
            roleCodes ?? Array.Empty<string>(),
            StringComparer.OrdinalIgnoreCase);
        _permissionCodes = permissionCodes;
        _currentUserId = currentUserId;
        _logoutAfterPasswordReset = logoutAfterPasswordReset;
        _logoutAfterAccountDeletion = logoutAfterAccountDeletion;
        if (_roleCodes.Contains("DIRECTION"))
        {
            _selectedTab = "roles";
        }
        UpdateReadOnlyMode();

        if (page == AdminPage.UsersRoles)
        {
            _ = LoadUserManagementAsync();
        }
    }

    public AdminPage Page { get; }

    public bool IsStructurePage => Page == AdminPage.Structure;

    public bool IsUsersRolesPage => Page == AdminPage.UsersRoles;

    public bool IsAuditPage => Page == AdminPage.Audit;

    public bool IsFiscalPeriodsPage => Page == AdminPage.FiscalPeriods;

    public bool IsNumberingPage => Page == AdminPage.Numbering;

    public bool IsTaxesPaymentsPage => Page == AdminPage.TaxesPayments;

    public bool IsUsersTab => SelectedTab == "users";

    public bool IsRolesTab => SelectedTab == "roles";

    public bool IsTaxesTab => SelectedSettingsTab == "taxes";

    public bool IsPaymentsTab => SelectedSettingsTab == "payments";

    public bool IsDialogOpen => !string.IsNullOrEmpty(DialogKind);

    public bool IsAssignRolesDialog => DialogKind == "assign-roles";

    public bool IsActivationDialog => DialogKind == "activate-user";

    public bool IsRoleEditorDialog => DialogKind == "role-editor";

    public bool IsRoleDeleteDialog => DialogKind == "delete-role";

    public bool IsResetPasswordDialog => DialogKind == "reset-password";

    public bool IsUserDeletionDialog => DialogKind == "delete-user";

    public bool HasFeedback => !string.IsNullOrWhiteSpace(FeedbackMessage);

    public bool HasUsersError => !string.IsNullOrWhiteSpace(UsersErrorMessage);

    public bool HasRolesError => !string.IsNullOrWhiteSpace(RolesErrorMessage);

    public bool HasUsersLoadSummary => !string.IsNullOrWhiteSpace(UsersLoadSummary);

    public bool HasUsers => Users.Count > 0;

    public bool IsUsersEmpty => !IsLoading && Users.Count == 0;

    public bool HasRoles => Roles.Count > 0;

    public bool IsRolesEmpty => !IsLoading && Roles.Count == 0;

    public bool HasRoleOptions => RoleOptions.Count > 0;

    public bool HasPermissionOptions => PermissionOptions.Count > 0;

    public bool IsRoleOptionsEmpty => RoleOptions.Count == 0;

    public bool CanViewUsers =>
        _roleCodes.Contains("ADMIN") || _roleCodes.Contains("AUDITEUR");

    public bool CanManageUsers =>
        Page == AdminPage.UsersRoles && _roleCodes.Contains("ADMIN");

    public bool CanManageRoles =>
        Page == AdminPage.UsersRoles && RoleAccessPolicy.CanManageRoles(_roleCodes);

    public bool CanShowUsersTab => CanViewUsers;

    public bool CanEditRoleCode => EditingRole is not { IsSystem: true };

    public bool IsEditingRole => EditingRole is not null;

    public bool CanSaveRole => CanManageRoles && !IsBusy && !IsLoading;

    public override bool IsInteractive =>
        Page == AdminPage.TaxesPayments || CanManageRoles || base.IsInteractive;

    public bool IsNotLoading => !IsLoading && !IsBusy;

    public bool CanActivateSelectedUser => !IsBusy && SelectedUser is { IsActive: false };

    public bool CanDeactivateSelectedUser => !IsBusy && SelectedUser is { IsActive: true };

    public bool CanUnlockSelectedUser => !IsBusy && SelectedUser is { IsLocked: true };

    public bool CanAssignRoles =>
        CanManageUsers && !IsBusy && SelectedUser is not null && HasRoleOptions;

    public string DialogTitle => DialogKind switch
    {
        "assign-roles" => "Attribuer des rôles",
        "activate-user" => "Vérifier le compte avant activation",
        "role-editor" => EditingRole is null ? "Créer un rôle" : "Modifier un rôle",
        "delete-role" => "Supprimer le rôle",
        "reset-password" => "Réinitialiser le mot de passe",
        "delete-user" => "Programmer la suppression du compte",
        _ => string.Empty
    };

    [RelayCommand]
    private void ShowUsersTab()
    {
        if (!CanViewUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de consulter les utilisateurs.";
            return;
        }

        SelectedTab = "users";
    }

    [RelayCommand]
    private void ShowRolesTab() => SelectedTab = "roles";

    [RelayCommand]
    private void ShowTaxesTab() => SelectedSettingsTab = "taxes";

    [RelayCommand]
    private void ShowPaymentsTab() => SelectedSettingsTab = "payments";

    [RelayCommand]
    private async Task RefreshUsersAsync() => await LoadUserManagementAsync();

    [RelayCommand]
    private async Task SearchUsersAsync() => await LoadUserManagementAsync();

    [RelayCommand]
    private void ShowCreateRoleDialog()
    {
        if (!CanManageRoles)
        {
            FeedbackMessage = "Seuls ADMIN et DIRECTION peuvent gérer les rôles.";
            return;
        }

        EditingRole = null;
        RoleCode = string.Empty;
        RoleLabel = string.Empty;
        RoleDescription = string.Empty;
        foreach (var permission in PermissionOptions)
        {
            permission.IsSelected = false;
        }

        DialogKind = "role-editor";
    }

    [RelayCommand]
    private void ShowEditRoleDialog(AuthenticationApiClient.RoleAccount role)
    {
        if (!CanManageRoles)
        {
            FeedbackMessage = "Seuls ADMIN et DIRECTION peuvent gérer les rôles.";
            return;
        }

        EditingRole = role;
        RoleCode = role.Code;
        RoleLabel = role.Label ?? role.Code;
        RoleDescription = role.Description ?? string.Empty;
        var permissionCodes = new HashSet<string>(
            role.PermissionCodes ?? Array.Empty<string>(),
            StringComparer.OrdinalIgnoreCase);
        foreach (var permission in PermissionOptions)
        {
            permission.IsSelected = permissionCodes.Contains(permission.Code);
        }

        DialogKind = "role-editor";
    }

    [RelayCommand]
    private void ShowDeleteRoleDialog(AuthenticationApiClient.RoleAccount role)
    {
        if (!CanManageRoles || role.IsSystem || role.AssignedUserCount > 0)
        {
            FeedbackMessage = role.AssignedUserCount > 0
                ? "Ce rôle est attribué à un utilisateur et ne peut pas être supprimé."
                : "Ce rôle système ne peut pas être supprimé.";
            return;
        }

        RolePendingDelete = role;
        DialogKind = "delete-role";
    }

    [RelayCommand]
    private void ShowResetUserPasswordDialog(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers || !user.CanResetPassword)
        {
            FeedbackMessage = "Ce compte ne peut pas recevoir de nouveau mot de passe.";
            return;
        }

        SelectedUser = user;
        AdminNewPassword = string.Empty;
        AdminNewPasswordConfirmation = string.Empty;
        DialogKind = "reset-password";
    }

    [RelayCommand]
    private void ShowDeleteUserDialog(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers || !user.CanRequestDeletion)
        {
            FeedbackMessage = "La suppression est déjà programmée ou le compte est anonymisé.";
            return;
        }

        SelectedUser = user;
        DialogKind = "delete-user";
    }

    [RelayCommand]
    private async Task ResetUserPasswordAsync()
    {
        if (!CanManageUsers || SelectedUser is null || _authenticationApiClient is null
            || _accessToken is null || !SelectedUser.CanResetPassword)
        {
            FeedbackMessage = "Le compte ou la session administrateur est indisponible.";
            return;
        }

        if (AdminNewPassword.Length is < 12 or > 256
            || !string.Equals(
                AdminNewPassword, AdminNewPasswordConfirmation, StringComparison.Ordinal))
        {
            FeedbackMessage = "Le mot de passe doit contenir 12 caractères minimum et les deux saisies doivent correspondre.";
            return;
        }

        IsBusy = true;
        try
        {
            var userId = SelectedUser.Id;
            var login = SelectedUser.Login;
            await _authenticationApiClient.ResetUserPasswordAsync(
                userId,
                new AuthenticationApiClient.ResetPasswordRequest(
                    AdminNewPassword, AdminNewPasswordConfirmation),
                _accessToken);
            DialogKind = string.Empty;
            AdminNewPassword = string.Empty;
            AdminNewPasswordConfirmation = string.Empty;
            FeedbackMessage = $"Le mot de passe de « {login} » a été réinitialisé; ses sessions ont été révoquées.";
            if (userId == _currentUserId && _logoutAfterPasswordReset is not null)
            {
                await _logoutAfterPasswordReset();
            }
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Réinitialisation du mot de passe impossible : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ConfirmUserDeletionAsync()
    {
        if (!CanManageUsers || SelectedUser is null || !SelectedUser.CanRequestDeletion
            || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "Le compte ne peut pas être supprimé ou la session administrateur est absente.";
            return;
        }

        IsBusy = true;
        try
        {
            var deleted = await _authenticationApiClient.RequestUserDeletionAsync(
                SelectedUser.Id, _accessToken);
            ReplaceUser(deleted);
            DialogKind = string.Empty;
            FeedbackMessage = $"Le compte « {deleted.Login} » est désactivé. Son anonymisation est prévue dans 30 jours.";
            if (deleted.Id == _currentUserId && _logoutAfterAccountDeletion is not null)
            {
                await _logoutAfterAccountDeletion();
            }
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Programmation de la suppression impossible : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveRoleAsync()
    {
        if (!CanManageRoles || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "La gestion des rôles n’est pas autorisée ou la session API est absente.";
            return;
        }

        if (string.IsNullOrWhiteSpace(RoleCode) || string.IsNullOrWhiteSpace(RoleLabel))
        {
            FeedbackMessage = "Le code et le libellé du rôle sont obligatoires.";
            return;
        }

        IsBusy = true;
        try
        {
            var request = new AuthenticationApiClient.RoleSaveRequest(
                RoleCode.Trim().ToUpperInvariant(),
                RoleLabel.Trim(),
                string.IsNullOrWhiteSpace(RoleDescription) ? null : RoleDescription.Trim(),
                PermissionOptions.Where(option => option.IsSelected)
                    .Select(option => option.Code)
                    .ToArray());
            await _authenticationApiClient.SaveRoleAsync(
                request, EditingRole?.Id, _accessToken);
            DialogKind = string.Empty;
            FeedbackMessage = $"Le rôle « {request.Code} » a été enregistré.";
            await LoadUserManagementAsync();
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Enregistrement du rôle impossible : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ConfirmDeleteRoleAsync()
    {
        if (!CanManageRoles || RolePendingDelete is null
            || RolePendingDelete.IsSystem || RolePendingDelete.AssignedUserCount > 0
            || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "Le rôle ne peut pas être supprimé. Vérifiez qu’il n’est pas attribué.";
            return;
        }

        IsBusy = true;
        try
        {
            var deletedCode = RolePendingDelete.Code;
            await _authenticationApiClient.DeleteRoleAsync(RolePendingDelete.Id, _accessToken);
            RolePendingDelete = null;
            DialogKind = string.Empty;
            FeedbackMessage = $"Le rôle « {deletedCode} » a été supprimé.";
            await LoadUserManagementAsync();
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Suppression du rôle impossible : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowActivationDialog(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        if (user.IsActive)
        {
            FeedbackMessage = $"Le compte « {user.Login} » est déjà actif.";
            return;
        }

        SelectedUser = user;
        EditLogin = user.Login;
        EditName = user.Name;
        EditFirstName = user.FirstName ?? string.Empty;
        EditEmail = user.Email ?? string.Empty;
        EditPhone = user.Phone ?? string.Empty;
        SelectedActivationRole = RoleOptions.FirstOrDefault(role =>
            user.Roles.Contains(role.Code, StringComparer.OrdinalIgnoreCase));
        FeedbackMessage = string.Empty;
        DialogKind = "activate-user";
    }

    [RelayCommand]
    private async Task DeactivateUserAsync(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        await SetUserStatusAsync(user, isActive: false);
    }

    [RelayCommand]
    private async Task UnlockUserAsync(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        SelectedUser = user;
        if (_authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "Sélectionnez un utilisateur à déverrouiller.";
            return;
        }

        IsBusy = true;
        try
        {
            var updated = await _authenticationApiClient.UnlockUserAsync(
                SelectedUser.Id,
                _accessToken);
            ReplaceUser(updated);
            FeedbackMessage = $"Le compte « {updated.Login} » est déverrouillé.";
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = FormatApiError("POST /api/users/{id}/unlock", exception);
        }
        catch (HttpRequestException exception)
        {
            FeedbackMessage = FormatHttpError("POST /api/users/{id}/unlock", exception);
        }
        catch (JsonException exception)
        {
            FeedbackMessage = $"POST /api/users/{{id}}/unlock : réponse JSON invalide ({exception.Message})";
        }
        catch (InvalidDataException exception)
        {
            FeedbackMessage = $"POST /api/users/{{id}}/unlock : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowAssignRolesDialog(AuthenticationApiClient.UserAccount user)
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        SelectedUser = user;
        SetSelectedRoles(user);
        SelectedRoleUser = SelectedUser;
        FeedbackMessage = string.Empty;
        DialogKind = "assign-roles";
    }

    [RelayCommand]
    private async Task ConfirmActivationAsync()
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        if (SelectedUser is null || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "La session ou le compte à activer est indisponible.";
            return;
        }

        if (SelectedActivationRole is null
            || !RoleOptions.Any(role => role.Id == SelectedActivationRole.Id))
        {
            FeedbackMessage = "Choisissez un rôle disponible avant d’activer le compte.";
            return;
        }

        IsBusy = true;
        try
        {
            var updated = await _authenticationApiClient.ActivateUserAsync(
                SelectedUser.Id,
                new AuthenticationApiClient.ActivateUserRequest(
                    EditLogin.Trim(),
                    EditName.Trim(),
                    string.IsNullOrWhiteSpace(EditFirstName) ? null : EditFirstName.Trim(),
                    string.IsNullOrWhiteSpace(EditEmail) ? null : EditEmail.Trim(),
                    string.IsNullOrWhiteSpace(EditPhone) ? null : EditPhone.Trim(),
                    [SelectedActivationRole.Id]),
                _accessToken);
            ReplaceUser(updated);
            DialogKind = string.Empty;
            FeedbackMessage = $"Le compte « {updated.Login} » est activé avec le rôle {updated.RoleLabels}.";
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = FormatApiError("POST /api/users/{id}/activate", exception);
        }
        catch (HttpRequestException exception)
        {
            FeedbackMessage = FormatHttpError("POST /api/users/{id}/activate", exception);
        }
        catch (JsonException exception)
        {
            FeedbackMessage = $"POST /api/users/{{id}}/activate : réponse JSON invalide ({exception.Message})";
        }
        catch (InvalidDataException exception)
        {
            FeedbackMessage = $"POST /api/users/{{id}}/activate : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveUserRolesAsync()
    {
        if (!CanManageUsers)
        {
            FeedbackMessage = "Votre rôle ne permet pas de modifier les comptes utilisateurs.";
            return;
        }

        if (SelectedRoleUser is null || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "Sélectionnez un utilisateur pour enregistrer ses rôles.";
            return;
        }

        IsBusy = true;
        try
        {
            var roleIds = RoleOptions
                .Where(role => role.IsSelected)
                .Select(role => role.Id)
                .ToArray();
            var updated = await _authenticationApiClient.AssignUserRolesAsync(
                SelectedRoleUser.Id,
                roleIds,
                _accessToken);
            ReplaceUser(updated);
            DialogKind = string.Empty;
            FeedbackMessage = $"Les rôles de « {updated.Login} » ont été mis à jour.";
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = FormatApiError("PUT /api/users/{id}/roles", exception);
        }
        catch (HttpRequestException exception)
        {
            FeedbackMessage = FormatHttpError("PUT /api/users/{id}/roles", exception);
        }
        catch (JsonException exception)
        {
            FeedbackMessage = $"PUT /api/users/{{id}}/roles : réponse JSON invalide ({exception.Message})";
        }
        catch (InvalidDataException exception)
        {
            FeedbackMessage = $"PUT /api/users/{{id}}/roles : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void CloseDialog() => DialogKind = string.Empty;

    partial void OnSelectedTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsUsersTab));
        OnPropertyChanged(nameof(IsRolesTab));
    }

    partial void OnSelectedSettingsTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsTaxesTab));
        OnPropertyChanged(nameof(IsPaymentsTab));
        UpdateReadOnlyMode();
    }

    partial void OnDialogKindChanged(string value)
    {
        OnPropertyChanged(nameof(IsDialogOpen));
        OnPropertyChanged(nameof(IsAssignRolesDialog));
        OnPropertyChanged(nameof(IsActivationDialog));
        OnPropertyChanged(nameof(IsRoleEditorDialog));
        OnPropertyChanged(nameof(IsRoleDeleteDialog));
        OnPropertyChanged(nameof(IsResetPasswordDialog));
        OnPropertyChanged(nameof(IsUserDeletionDialog));
        OnPropertyChanged(nameof(DialogTitle));
    }

    partial void OnUsersChanged(ObservableCollection<AuthenticationApiClient.UserAccount> value)
    {
        OnPropertyChanged(nameof(HasUsers));
        OnPropertyChanged(nameof(IsUsersEmpty));
    }

    partial void OnRolesChanged(ObservableCollection<AuthenticationApiClient.RoleAccount> value)
    {
        OnPropertyChanged(nameof(HasRoles));
        OnPropertyChanged(nameof(IsRolesEmpty));
    }

    partial void OnRoleOptionsChanged(ObservableCollection<RoleOption> value)
    {
        OnPropertyChanged(nameof(HasRoleOptions));
        OnPropertyChanged(nameof(IsRoleOptionsEmpty));
        OnPropertyChanged(nameof(CanAssignRoles));
    }

    partial void OnPermissionOptionsChanged(ObservableCollection<PermissionOption> value) =>
        OnPropertyChanged(nameof(HasPermissionOptions));

    partial void OnEditingRoleChanged(AuthenticationApiClient.RoleAccount? value)
    {
        OnPropertyChanged(nameof(CanEditRoleCode));
        OnPropertyChanged(nameof(IsEditingRole));
        OnPropertyChanged(nameof(DialogTitle));
    }

    partial void OnSelectedUserChanged(AuthenticationApiClient.UserAccount? value)
    {
        OnPropertyChanged(nameof(CanActivateSelectedUser));
        OnPropertyChanged(nameof(CanDeactivateSelectedUser));
        OnPropertyChanged(nameof(CanUnlockSelectedUser));
        OnPropertyChanged(nameof(CanAssignRoles));
    }

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsUsersEmpty));
        OnPropertyChanged(nameof(IsRolesEmpty));
        OnPropertyChanged(nameof(IsNotLoading));
        OnPropertyChanged(nameof(CanSaveRole));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanActivateSelectedUser));
        OnPropertyChanged(nameof(CanDeactivateSelectedUser));
        OnPropertyChanged(nameof(CanUnlockSelectedUser));
        OnPropertyChanged(nameof(CanAssignRoles));
        OnPropertyChanged(nameof(IsNotLoading));
        OnPropertyChanged(nameof(CanSaveRole));
    }

    partial void OnFeedbackMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasFeedback));

    partial void OnUsersErrorMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasUsersError));

    partial void OnRolesErrorMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasRolesError));

    partial void OnUsersLoadSummaryChanged(string value) =>
        OnPropertyChanged(nameof(HasUsersLoadSummary));

    private async Task LoadUserManagementAsync()
    {
        if (_authenticationApiClient is null || _accessToken is null)
        {
            UsersErrorMessage = "Session API absente : reconnectez-vous puis rouvrez Utilisateurs & rôles.";
            return;
        }

        IsLoading = true;
        FeedbackMessage = string.Empty;
        UsersErrorMessage = string.Empty;
        RolesErrorMessage = string.Empty;
        UsersLoadSummary = string.Empty;
        if (CanViewUsers)
        {
            try
            {
                var selectedId = SelectedUser?.Id;
                Users = new ObservableCollection<AuthenticationApiClient.UserAccount>(
                    await _authenticationApiClient.GetUsersAsync(_accessToken, UserSearchText));
                SelectedUser = Users.FirstOrDefault(user => user.Id == selectedId)
                    ?? Users.FirstOrDefault();
                UsersLoadSummary = string.IsNullOrWhiteSpace(UserSearchText)
                    ? $"GET /api/users : {Users.Count} compte(s) reçu(s)."
                    : $"Recherche « {UserSearchText.Trim()} » : {Users.Count} compte(s) trouvé(s).";
            }
            catch (AuthenticationApiException exception)
            {
                UsersErrorMessage = FormatApiError("GET /api/users", exception);
                Debug.WriteLine(UsersErrorMessage);
            }
            catch (HttpRequestException exception)
            {
                UsersErrorMessage = FormatHttpError("GET /api/users", exception);
                Debug.WriteLine(exception);
            }
            catch (JsonException exception)
            {
                UsersErrorMessage = $"GET /api/users : réponse JSON invalide ({exception.Message})";
                Debug.WriteLine(exception);
            }
            catch (InvalidDataException exception)
            {
                UsersErrorMessage = $"GET /api/users : {exception.Message}";
                Debug.WriteLine(exception);
            }
        }
        else
        {
            Users = [];
            UsersErrorMessage = string.Empty;
            UsersLoadSummary = string.Empty;
        }

        try
        {
            Roles = new ObservableCollection<AuthenticationApiClient.RoleAccount>(
                await _authenticationApiClient.GetRolesAsync(_accessToken));
            RoleOptions = new ObservableCollection<RoleOption>(
                Roles.Select(role => new RoleOption(role)));
            if (CanManageRoles)
            {
                var permissions = await _authenticationApiClient.GetPermissionsAsync(_accessToken);
                PermissionOptions = new ObservableCollection<PermissionOption>(
                    permissions.Select(permission => new PermissionOption(permission)));
            }
        }
        catch (AuthenticationApiException exception)
        {
            RolesErrorMessage = FormatApiError("GET /api/roles", exception);
            Debug.WriteLine(RolesErrorMessage);
        }
        catch (HttpRequestException exception)
        {
            RolesErrorMessage = FormatHttpError("GET /api/roles", exception);
            Debug.WriteLine(exception);
        }
        catch (JsonException exception)
        {
            RolesErrorMessage = $"GET /api/roles : réponse JSON invalide ({exception.Message})";
            Debug.WriteLine(exception);
        }
        catch (InvalidDataException exception)
        {
            RolesErrorMessage = $"GET /api/roles : {exception.Message}";
            Debug.WriteLine(exception);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SetUserStatusAsync(
        AuthenticationApiClient.UserAccount user,
        bool isActive)
    {
        SelectedUser = user;
        if (_authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "La session API est indisponible. Reconnectez-vous puis réessayez.";
            return;
        }

        IsBusy = true;
        try
        {
            var updated = await _authenticationApiClient.SetUserStatusAsync(
                user.Id,
                isActive,
                _accessToken);
            ReplaceUser(updated);
            FeedbackMessage = isActive
                ? $"Le compte « {updated.Login} » est activé."
                : $"Le compte « {updated.Login} » est désactivé.";
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = FormatApiError("PATCH /api/users/{id}/status", exception);
        }
        catch (HttpRequestException exception)
        {
            FeedbackMessage = FormatHttpError("PATCH /api/users/{id}/status", exception);
        }
        catch (JsonException exception)
        {
            FeedbackMessage = $"PATCH /api/users/{{id}}/status : réponse JSON invalide ({exception.Message})";
        }
        catch (InvalidDataException exception)
        {
            FeedbackMessage = $"PATCH /api/users/{{id}}/status : {exception.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void SetSelectedRoles(AuthenticationApiClient.UserAccount user)
    {
        foreach (var role in RoleOptions)
        {
            role.IsSelected = user.Roles.Any(
                code => string.Equals(code, role.Code, StringComparison.OrdinalIgnoreCase));
        }
    }

    private void UpdateReadOnlyMode()
    {
        var feature = Page == AdminPage.TaxesPayments
            ? SelectedSettingsTab == "payments"
                ? AppFeature.PaymentMethods
                : AppFeature.Taxes
            : RoleAccessPolicy.GetFeature(Page);
        var isReadOnly = !CanManageRoles
            && RoleAccessPolicy.GetAccess(_roleCodes, feature, _permissionCodes) == PageAccess.ReadOnly;
        if (IsReadOnly != isReadOnly)
        {
            IsReadOnly = isReadOnly;
            OnPropertyChanged(nameof(CanManageUsers));
        }
    }

    private void ReplaceUser(AuthenticationApiClient.UserAccount updated)
    {
        var index = -1;
        for (var position = 0; position < Users.Count; position++)
        {
            if (Users[position].Id == updated.Id)
            {
                index = position;
                break;
            }
        }

        if (index >= 0)
        {
            Users[index] = updated;
        }

        SelectedUser = updated;
        if (SelectedRoleUser?.Id == updated.Id)
        {
            SelectedRoleUser = updated;
        }
    }

    private static string FormatApiError(string endpoint, AuthenticationApiException exception) =>
        $"{endpoint} a échoué (HTTP {(int)exception.StatusCode}) : {exception.Message}";

    private static string FormatHttpError(string endpoint, HttpRequestException exception)
    {
        var status = exception.StatusCode is { } statusCode
            ? $" (HTTP {(int)statusCode})"
            : string.Empty;
        return $"{endpoint} : erreur réseau{status} — {exception.Message}";
    }

    private static string GetTitle(AdminPage page) => page switch
    {
        AdminPage.Structure => "Paramètres de la structure",
        AdminPage.UsersRoles => "Utilisateurs & rôles",
        AdminPage.Audit => "Journal d’audit",
        AdminPage.FiscalPeriods => "Exercices & périodes comptables",
        AdminPage.Numbering => "Séquences de numérotation",
        AdminPage.TaxesPayments => "Paramètres fiscaux & paiements",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    private static string GetDescription(AdminPage page) => page switch
    {
        AdminPage.Structure => "Informations légales, devise principale et mentions des factures",
        AdminPage.UsersRoles => "Gestion des comptes, des rôles et des permissions",
        AdminPage.Audit => "Historique des actions enregistrées dans l’application",
        AdminPage.FiscalPeriods => "Paramétrage des exercices et de leurs périodes",
        AdminPage.Numbering => "Format et progression des numéros de documents",
        AdminPage.TaxesPayments => "Configuration des taxes et des modes de paiement",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };
}

public partial class RoleOption : ObservableObject
{
    public RoleOption(AuthenticationApiClient.RoleAccount role)
    {
        Id = role.Id;
        Code = role.Code;
        Label = string.IsNullOrWhiteSpace(role.Label) ? role.Code : role.Label;
        Description = role.Description;
    }

    public int Id { get; }

    public string Code { get; }

    public string Label { get; }

    public string? Description { get; }

    [ObservableProperty]
    private bool _isSelected;
}

public partial class PermissionOption : ObservableObject
{
    public PermissionOption(AuthenticationApiClient.PermissionAccount permission)
    {
        Code = permission.Code;
        Module = permission.Module;
        Action = permission.Action;
        Label = permission.Label;
    }

    public string Code { get; }

    public string Module { get; }

    public string Action { get; }

    public string Label { get; }

    [ObservableProperty]
    private bool _isSelected;
}
