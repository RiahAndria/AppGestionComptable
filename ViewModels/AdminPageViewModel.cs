using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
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
    private readonly Func<Task>? _refreshAccountingExercises;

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
    private ObservableCollection<AuthenticationApiClient.AccountingExercise> _accountingExercises = [];

    [ObservableProperty]
    private ObservableCollection<AuthenticationApiClient.AccountingPeriod> _filteredAccountingPeriods = [];

    [ObservableProperty]
    private AuthenticationApiClient.AccountingExercise? _selectedAccountingExercise;

    [ObservableProperty]
    private string _exerciseCode = string.Empty;

    [ObservableProperty]
    private string _exerciseLabel = string.Empty;

    [ObservableProperty]
    private DateTimeOffset? _exerciseStartDate;

    [ObservableProperty]
    private DateTimeOffset? _exerciseEndDate;

    [ObservableProperty]
    private bool _exerciseIsActive = true;

    [ObservableProperty]
    private string _periodFilter = "ALL";

    [ObservableProperty]
    private string _fiscalPeriodsFeedback = string.Empty;

    [ObservableProperty]
    private string _fiscalPeriodsError = string.Empty;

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
        Func<Task>? logoutAfterAccountDeletion = null,
        Func<Task>? refreshAccountingExercises = null)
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
        _refreshAccountingExercises = refreshAccountingExercises;
        if (_roleCodes.Contains("DIRECTION"))
        {
            _selectedTab = "roles";
        }
        UpdateReadOnlyMode();

        if (page == AdminPage.UsersRoles)
        {
            _ = LoadUserManagementAsync();
        }
        else if (page == AdminPage.FiscalPeriods)
        {
            _ = LoadAccountingExercisesAsync();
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

    public bool IsCreateAccountingExerciseDialog => DialogKind == "create-exercise";

    public bool IsCloseExercisePrecheckDialog => DialogKind == "precheck-close-exercise";

    public bool IsLockExercisePrecheckDialog => DialogKind == "precheck-lock-exercise";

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

    public bool HasAccountingExercises => AccountingExercises.Count > 0;

    public bool IsAccountingExercisesEmpty => !IsLoading && AccountingExercises.Count == 0;

    public bool HasAccountingPeriods => FilteredAccountingPeriods.Count > 0;

    public bool HasAnyAccountingPeriods => SelectedAccountingExercise?.Periods.Count > 0;

    public bool HasSelectedAccountingExercise => SelectedAccountingExercise is not null;

    public bool IsAccountingExerciseSelectionEmpty =>
        HasAccountingExercises && SelectedAccountingExercise is null;

    public bool IsAccountingPeriodsEmpty => SelectedAccountingExercise is not null && !HasAnyAccountingPeriods;

    public bool IsFilteredAccountingPeriodsEmpty =>
        HasAnyAccountingPeriods && !HasAccountingPeriods;

    public bool HasFiscalPeriodsFeedback => !string.IsNullOrWhiteSpace(FiscalPeriodsFeedback);

    public bool HasFiscalPeriodsError => !string.IsNullOrWhiteSpace(FiscalPeriodsError);

    public string AccountingPeriodsTitle => SelectedAccountingExercise is null
        ? "Périodes comptables"
        : $"Périodes comptables — {SelectedAccountingExercise.StartDate.Year}";

    public string ActiveExerciseSummary =>
        AccountingExercises.FirstOrDefault(exercise => exercise.Status == "OUVERT")?.DisplayLabel
        ?? "Aucun exercice ouvert";

    public string OpenPeriodsSummary => SelectedAccountingExercise is null
        ? "—"
        : $"{SelectedAccountingExercise.Periods.Count(period => period.IsOpen)}/{SelectedAccountingExercise.Periods.Count}";

    public string ExerciseEndDateSummary => SelectedAccountingExercise?.EndDateLabel ?? "—";

    public string TotalExercisesSummary => AccountingExercises.Count.ToString(CultureInfo.InvariantCulture);

    public int PastOpenPeriodsCount => SelectedAccountingExercise?.Periods.Count(period =>
        period.IsOpen && period.EndDate < DateOnly.FromDateTime(DateTime.Today)) ?? 0;

    public bool CanManageFiscalPeriods => Page == AdminPage.FiscalPeriods && !IsReadOnly && !IsBusy && !IsLoading;

    public bool CanCreateAccountingExercise => CanManageFiscalPeriods;

    public bool CanCloseSelectedAccountingExercise =>
        CanManageFiscalPeriods && SelectedAccountingExercise?.Status == "OUVERT";

    public bool CanLockSelectedAccountingExercise =>
        CanManageFiscalPeriods && SelectedAccountingExercise?.Status == "CLOTURE";

    public bool CanManageSelectedAccountingExercise => CanManageFiscalPeriods
        && SelectedAccountingExercise?.Status == "OUVERT";

    public bool CanClosePastPeriods => CanManageSelectedAccountingExercise && PastOpenPeriodsCount > 0;

    public bool CanConfirmExerciseClose =>
        IsCloseExercisePrecheckDialog && CanManageFiscalPeriods
        && SelectedAccountingExercise is { Status: "OUVERT", ProvisionalEntryCount: 0 };

    public bool HasProvisionalEntriesToClose =>
        IsCloseExercisePrecheckDialog && SelectedAccountingExercise is { ProvisionalEntryCount: > 0 };

    public bool CanConfirmExerciseLock =>
        IsLockExercisePrecheckDialog && CanLockSelectedAccountingExercise;

    public bool IsAllPeriodsFilter => PeriodFilter == "ALL";

    public bool IsOpenPeriodsFilter => PeriodFilter == "OPEN";

    public bool IsClosedPeriodsFilter => PeriodFilter == "CLOSED";

    public bool IsEntriesPeriodsFilter => PeriodFilter == "ENTRIES";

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
        "create-exercise" => "Nouvel exercice comptable",
        "precheck-close-exercise" => "Pré-contrôle de clôture",
        "precheck-lock-exercise" => "Pré-contrôle de verrouillage",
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
    private async Task RefreshAccountingExercisesAsync() => await LoadAccountingExercisesAsync();

    [RelayCommand]
    private void ShowCreateAccountingExerciseDialog()
    {
        if (!CanCreateAccountingExercise)
        {
            return;
        }

        ExerciseCode = string.Empty;
        ExerciseLabel = string.Empty;
        ExerciseStartDate = null;
        ExerciseEndDate = null;
        ExerciseIsActive = true;
        FiscalPeriodsError = string.Empty;
        DialogKind = "create-exercise";
    }

    [RelayCommand]
    private async Task ShowCloseExercisePrecheckAsync()
    {
        if (!CanCloseSelectedAccountingExercise)
        {
            return;
        }

        await LoadAccountingExercisesAsync();
        if (HasFiscalPeriodsError || !CanCloseSelectedAccountingExercise)
        {
            return;
        }

        DialogKind = "precheck-close-exercise";
    }

    [RelayCommand]
    private async Task ShowLockExercisePrecheckAsync()
    {
        if (!CanLockSelectedAccountingExercise)
        {
            return;
        }

        await LoadAccountingExercisesAsync();
        if (HasFiscalPeriodsError || !CanLockSelectedAccountingExercise)
        {
            return;
        }

        DialogKind = "precheck-lock-exercise";
    }

    [RelayCommand]
    private async Task CreateAccountingExerciseAsync()
    {
        if (!CanManageFiscalPeriods)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(ExerciseCode)
            || ExerciseStartDate is not { } startDateValue
            || ExerciseEndDate is not { } endDateValue)
        {
            FiscalPeriodsError = "Le code et les deux dates de l’exercice sont obligatoires.";
            FiscalPeriodsFeedback = string.Empty;
            return;
        }

        var startDate = DateOnly.FromDateTime(startDateValue.DateTime);
        var endDate = DateOnly.FromDateTime(endDateValue.DateTime);
        if (endDate < startDate)
        {
            FiscalPeriodsError = "La date de clôture doit être égale ou postérieure à la date d’ouverture.";
            FiscalPeriodsFeedback = string.Empty;
            return;
        }

        if (_authenticationApiClient is null || string.IsNullOrWhiteSpace(_accessToken))
        {
            FiscalPeriodsError = "La session API est absente. Reconnectez-vous puis réessayez.";
            return;
        }

        IsBusy = true;
        FiscalPeriodsError = string.Empty;
        FiscalPeriodsFeedback = string.Empty;
        try
        {
            var created = await _authenticationApiClient.CreateAccountingExerciseAsync(
                new AuthenticationApiClient.CreateAccountingExerciseRequest(
                    ExerciseCode,
                    string.IsNullOrWhiteSpace(ExerciseLabel) ? null : ExerciseLabel,
                    startDate,
                    endDate,
                    ExerciseIsActive),
                _accessToken);
            ExerciseCode = string.Empty;
            ExerciseLabel = string.Empty;
            ExerciseStartDate = null;
            ExerciseEndDate = null;
            var activateCreatedExercise = ExerciseIsActive;
            ExerciseIsActive = true;
            DialogKind = string.Empty;
            FiscalPeriodsFeedback =
                $"L’exercice « {created.DisplayLabel} » et ses {created.Periods.Count} période(s) ont été créés"
                + (activateCreatedExercise ? " et activés." : " en état clôturé.");
            await LoadAccountingExercisesAsync(preferOpen: activateCreatedExercise);
            if (!activateCreatedExercise)
            {
                SelectedAccountingExercise = AccountingExercises.FirstOrDefault(exercise => exercise.Id == created.Id);
            }
        }
        catch (Exception exception) when (IsFiscalApiException(exception))
        {
            FiscalPeriodsError = FormatFiscalApiError("POST /api/accounting/exercises", exception);
            Debug.WriteLine(exception);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CloseAccountingExerciseAsync()
    {
        if (!CanCloseSelectedAccountingExercise || SelectedAccountingExercise is null)
        {
            return;
        }

        await RunAccountingExerciseActionAsync(
            $"POST /api/accounting/exercises/{SelectedAccountingExercise.Id}/close",
            () => _authenticationApiClient!.CloseAccountingExerciseAsync(
                SelectedAccountingExercise.Id, _accessToken!),
            $"L’exercice « {SelectedAccountingExercise.DisplayLabel} » est clôturé.");
        if (!HasFiscalPeriodsError)
        {
            DialogKind = string.Empty;
        }
    }

    [RelayCommand]
    private async Task LockAccountingExerciseAsync()
    {
        if (!CanLockSelectedAccountingExercise || SelectedAccountingExercise is null)
        {
            return;
        }

        await RunAccountingExerciseActionAsync(
            $"POST /api/accounting/exercises/{SelectedAccountingExercise.Id}/lock",
            () => _authenticationApiClient!.LockAccountingExerciseAsync(
                SelectedAccountingExercise.Id, _accessToken!),
            $"L’exercice « {SelectedAccountingExercise.DisplayLabel} » est verrouillé.");
        if (!HasFiscalPeriodsError)
        {
            DialogKind = string.Empty;
        }
    }

    [RelayCommand]
    private async Task ClosePastAccountingPeriodsAsync()
    {
        if (!CanClosePastPeriods || SelectedAccountingExercise is null)
        {
            return;
        }

        var exercise = SelectedAccountingExercise;
        await RunAccountingExerciseActionAsync(
            $"POST /api/accounting/exercises/{exercise.Id}/periods/close-past",
            () => _authenticationApiClient!.ClosePastAccountingPeriodsAsync(exercise.Id, _accessToken!),
            $"Les périodes échues ouvertes de l’exercice « {exercise.DisplayLabel} » ont été fermées.");
    }

    [RelayCommand]
    private void ShowAllPeriods() => PeriodFilter = "ALL";

    [RelayCommand]
    private void ShowOpenPeriods() => PeriodFilter = "OPEN";

    [RelayCommand]
    private void ShowClosedPeriods() => PeriodFilter = "CLOSED";

    [RelayCommand]
    private void ShowPeriodsWithEntries() => PeriodFilter = "ENTRIES";

    [RelayCommand]
    private async Task ToggleAccountingPeriodAsync(AuthenticationApiClient.AccountingPeriod? period)
    {
        if (!CanManageSelectedAccountingExercise || SelectedAccountingExercise is null || period is null)
        {
            return;
        }

        await RunAccountingExerciseActionAsync(
            $"PATCH /api/accounting/exercises/{SelectedAccountingExercise.Id}/periods/{period.Id}",
            () => _authenticationApiClient!.SetAccountingPeriodStatusAsync(
                SelectedAccountingExercise.Id,
                period.Id,
                !period.IsOpen,
                _accessToken!),
            $"La période {period.Number} est maintenant {(period.IsOpen ? "fermée" : "ouverte")}.");
    }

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
        OnPropertyChanged(nameof(IsCreateAccountingExerciseDialog));
        OnPropertyChanged(nameof(IsCloseExercisePrecheckDialog));
        OnPropertyChanged(nameof(IsLockExercisePrecheckDialog));
        OnPropertyChanged(nameof(CanConfirmExerciseClose));
        OnPropertyChanged(nameof(CanConfirmExerciseLock));
        OnPropertyChanged(nameof(HasProvisionalEntriesToClose));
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
        NotifyFiscalPeriodProperties();
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanActivateSelectedUser));
        OnPropertyChanged(nameof(CanDeactivateSelectedUser));
        OnPropertyChanged(nameof(CanUnlockSelectedUser));
        OnPropertyChanged(nameof(CanAssignRoles));
        OnPropertyChanged(nameof(IsNotLoading));
        OnPropertyChanged(nameof(CanSaveRole));
        NotifyFiscalPeriodProperties();
    }

    partial void OnAccountingExercisesChanged(
        ObservableCollection<AuthenticationApiClient.AccountingExercise> value)
    {
        OnPropertyChanged(nameof(HasAccountingExercises));
        OnPropertyChanged(nameof(IsAccountingExercisesEmpty));
        OnPropertyChanged(nameof(IsAccountingExerciseSelectionEmpty));
        OnPropertyChanged(nameof(ActiveExerciseSummary));
        OnPropertyChanged(nameof(TotalExercisesSummary));
        NotifyFiscalPeriodProperties();
    }

    partial void OnSelectedAccountingExerciseChanged(
        AuthenticationApiClient.AccountingExercise? value)
    {
        RefreshFilteredAccountingPeriods();
        NotifyFiscalPeriodProperties();
    }

    partial void OnPeriodFilterChanged(string value)
    {
        RefreshFilteredAccountingPeriods();
        OnPropertyChanged(nameof(IsAllPeriodsFilter));
        OnPropertyChanged(nameof(IsOpenPeriodsFilter));
        OnPropertyChanged(nameof(IsClosedPeriodsFilter));
        OnPropertyChanged(nameof(IsEntriesPeriodsFilter));
    }

    partial void OnFilteredAccountingPeriodsChanged(
        ObservableCollection<AuthenticationApiClient.AccountingPeriod> value)
    {
        OnPropertyChanged(nameof(HasAccountingPeriods));
        OnPropertyChanged(nameof(IsFilteredAccountingPeriodsEmpty));
    }

    partial void OnFiscalPeriodsFeedbackChanged(string value) =>
        OnPropertyChanged(nameof(HasFiscalPeriodsFeedback));

    partial void OnFiscalPeriodsErrorChanged(string value) =>
        OnPropertyChanged(nameof(HasFiscalPeriodsError));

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

    private async Task LoadAccountingExercisesAsync(bool preferOpen = false)
    {
        if (_authenticationApiClient is null || string.IsNullOrWhiteSpace(_accessToken))
        {
            FiscalPeriodsError = "La session API est absente. Reconnectez-vous puis réessayez.";
            return;
        }

        var selectedId = SelectedAccountingExercise?.Id;
        IsLoading = true;
        FiscalPeriodsError = string.Empty;
        try
        {
            var exercises = await _authenticationApiClient.GetAccountingExercisesAsync(_accessToken);
            AccountingExercises = new ObservableCollection<AuthenticationApiClient.AccountingExercise>(exercises);
            SelectedAccountingExercise = (!preferOpen && selectedId is not null
                    ? exercises.FirstOrDefault(exercise => exercise.Id == selectedId)
                    : null)
                ?? exercises.FirstOrDefault(exercise => exercise.Status == "OUVERT");

            if (_refreshAccountingExercises is not null)
            {
                await _refreshAccountingExercises();
            }
        }
        catch (Exception exception) when (IsFiscalApiException(exception))
        {
            FiscalPeriodsError = FormatFiscalApiError("GET /api/accounting/exercises", exception);
            Debug.WriteLine(exception);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task RunAccountingExerciseActionAsync(
        string endpoint,
        Func<Task<AuthenticationApiClient.AccountingExercise>> operation,
        string successMessage)
    {
        if (_authenticationApiClient is null || string.IsNullOrWhiteSpace(_accessToken))
        {
            FiscalPeriodsError = "La session API est absente. Reconnectez-vous puis réessayez.";
            return;
        }

        IsBusy = true;
        FiscalPeriodsError = string.Empty;
        FiscalPeriodsFeedback = string.Empty;
        try
        {
            await operation();
            FiscalPeriodsFeedback = successMessage;
            await LoadAccountingExercisesAsync(preferOpen: false);
        }
        catch (Exception exception) when (IsFiscalApiException(exception))
        {
            FiscalPeriodsError = FormatFiscalApiError(endpoint, exception);
            Debug.WriteLine(exception);
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static bool IsFiscalApiException(Exception exception) =>
        exception is AuthenticationApiException
            or HttpRequestException
            or JsonException
            or InvalidDataException;

    private static string FormatFiscalApiError(string endpoint, Exception exception) =>
        exception switch
        {
            AuthenticationApiException api => FormatApiError(endpoint, api),
            HttpRequestException http => FormatHttpError(endpoint, http),
            JsonException json => $"{endpoint} : réponse JSON invalide ({json.Message})",
            InvalidDataException data => $"{endpoint} : {data.Message}",
            _ => $"{endpoint} a échoué."
        };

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
            NotifyFiscalPeriodProperties();
        }
    }

    private void NotifyFiscalPeriodProperties()
    {
        OnPropertyChanged(nameof(HasAccountingPeriods));
        OnPropertyChanged(nameof(HasAnyAccountingPeriods));
        OnPropertyChanged(nameof(HasSelectedAccountingExercise));
        OnPropertyChanged(nameof(IsAccountingExerciseSelectionEmpty));
        OnPropertyChanged(nameof(IsAccountingPeriodsEmpty));
        OnPropertyChanged(nameof(IsFilteredAccountingPeriodsEmpty));
        OnPropertyChanged(nameof(AccountingPeriodsTitle));
        OnPropertyChanged(nameof(OpenPeriodsSummary));
        OnPropertyChanged(nameof(ExerciseEndDateSummary));
        OnPropertyChanged(nameof(PastOpenPeriodsCount));
        OnPropertyChanged(nameof(CanManageFiscalPeriods));
        OnPropertyChanged(nameof(CanCreateAccountingExercise));
        OnPropertyChanged(nameof(CanCloseSelectedAccountingExercise));
        OnPropertyChanged(nameof(CanLockSelectedAccountingExercise));
        OnPropertyChanged(nameof(CanManageSelectedAccountingExercise));
        OnPropertyChanged(nameof(CanClosePastPeriods));
        OnPropertyChanged(nameof(CanConfirmExerciseClose));
        OnPropertyChanged(nameof(CanConfirmExerciseLock));
        OnPropertyChanged(nameof(HasProvisionalEntriesToClose));
    }

    private void RefreshFilteredAccountingPeriods()
    {
        var periods = SelectedAccountingExercise?.Periods ?? Array.Empty<AuthenticationApiClient.AccountingPeriod>();
        var filtered = PeriodFilter switch
        {
            "OPEN" => periods.Where(period => period.IsOpen),
            "CLOSED" => periods.Where(period => !period.IsOpen),
            "ENTRIES" => periods.Where(period => period.EntryCount > 0),
            _ => periods
        };
        FilteredAccountingPeriods = new ObservableCollection<AuthenticationApiClient.AccountingPeriod>(filtered);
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
