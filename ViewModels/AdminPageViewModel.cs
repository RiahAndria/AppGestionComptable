using System;
using System.Collections.ObjectModel;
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
    private AuthenticationApiClient.UserAccount? _selectedUser;

    [ObservableProperty]
    private AuthenticationApiClient.UserAccount? _selectedRoleUser;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;

    public AdminPageViewModel(
        AdminPage page,
        AuthenticationApiClient? authenticationApiClient = null,
        string? accessToken = null)
        : base(GetTitle(page), GetDescription(page))
    {
        Page = page;
        _authenticationApiClient = authenticationApiClient;
        _accessToken = accessToken;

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

    public bool HasFeedback => !string.IsNullOrWhiteSpace(FeedbackMessage);

    public bool HasUsers => Users.Count > 0;

    public bool IsUsersEmpty => !IsLoading && Users.Count == 0;

    public bool HasRoles => Roles.Count > 0;

    public bool IsRolesEmpty => !IsLoading && Roles.Count == 0;

    public bool HasRoleOptions => RoleOptions.Count > 0;

    public bool IsRoleOptionsEmpty => RoleOptions.Count == 0;

    public bool IsNotLoading => !IsLoading && !IsBusy;

    public bool CanActivateSelectedUser => !IsBusy && SelectedUser is { IsActive: false };

    public bool CanDeactivateSelectedUser => !IsBusy && SelectedUser is { IsActive: true };

    public bool CanUnlockSelectedUser => !IsBusy && SelectedUser is { IsLocked: true };

    public bool CanAssignRoles => !IsBusy && SelectedUser is not null && HasRoleOptions;

    public string DialogTitle => IsAssignRolesDialog ? "Attribuer des rôles" : string.Empty;

    [RelayCommand]
    private void ShowUsersTab() => SelectedTab = "users";

    [RelayCommand]
    private void ShowRolesTab() => SelectedTab = "roles";

    [RelayCommand]
    private void ShowTaxesTab() => SelectedSettingsTab = "taxes";

    [RelayCommand]
    private void ShowPaymentsTab() => SelectedSettingsTab = "payments";

    [RelayCommand]
    private async Task RefreshUsersAsync() => await LoadUserManagementAsync();

    [RelayCommand]
    private async Task ActivateSelectedUserAsync() =>
        await SetSelectedUserStatusAsync(isActive: true);

    [RelayCommand]
    private async Task DeactivateSelectedUserAsync() =>
        await SetSelectedUserStatusAsync(isActive: false);

    [RelayCommand]
    private async Task UnlockSelectedUserAsync()
    {
        if (SelectedUser is null || _authenticationApiClient is null || _accessToken is null)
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
            FeedbackMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            FeedbackMessage = "Impossible de joindre l’API. Vérifiez la connexion puis réessayez.";
        }
        catch (JsonException)
        {
            FeedbackMessage = "La réponse de l’API est invalide.";
        }
        catch (InvalidDataException)
        {
            FeedbackMessage = "La réponse de l’API est incomplète.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void ShowAssignRolesDialog()
    {
        if (SelectedUser is null)
        {
            FeedbackMessage = "Sélectionnez un utilisateur avant d’attribuer ses rôles.";
            return;
        }

        foreach (var role in RoleOptions)
        {
            role.IsSelected = SelectedUser.Roles.Any(
                code => string.Equals(code, role.Code, StringComparison.OrdinalIgnoreCase));
        }

        SelectedRoleUser = SelectedUser;
        FeedbackMessage = string.Empty;
        DialogKind = "assign-roles";
    }

    [RelayCommand]
    private async Task SaveUserRolesAsync()
    {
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
            FeedbackMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            FeedbackMessage = "Impossible de joindre l’API. Vérifiez la connexion puis réessayez.";
        }
        catch (JsonException)
        {
            FeedbackMessage = "La réponse de l’API est invalide.";
        }
        catch (InvalidDataException)
        {
            FeedbackMessage = "La réponse de l’API est incomplète.";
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
    }

    partial void OnDialogKindChanged(string value)
    {
        OnPropertyChanged(nameof(IsDialogOpen));
        OnPropertyChanged(nameof(IsAssignRolesDialog));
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
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanActivateSelectedUser));
        OnPropertyChanged(nameof(CanDeactivateSelectedUser));
        OnPropertyChanged(nameof(CanUnlockSelectedUser));
        OnPropertyChanged(nameof(CanAssignRoles));
        OnPropertyChanged(nameof(IsNotLoading));
    }

    partial void OnFeedbackMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasFeedback));

    private async Task LoadUserManagementAsync()
    {
        if (_authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "La session utilisateur est indisponible. Reconnectez-vous.";
            return;
        }

        IsLoading = true;
        FeedbackMessage = string.Empty;
        try
        {
            var usersTask = _authenticationApiClient.GetUsersAsync(_accessToken);
            var rolesTask = _authenticationApiClient.GetRolesAsync(_accessToken);
            await Task.WhenAll(usersTask, rolesTask);

            var selectedId = SelectedUser?.Id;
            Users = new ObservableCollection<AuthenticationApiClient.UserAccount>(
                await usersTask);
            Roles = new ObservableCollection<AuthenticationApiClient.RoleAccount>(
                await rolesTask);
            RoleOptions = new ObservableCollection<RoleOption>(
                Roles.Select(role => new RoleOption(role)));
            SelectedUser = Users.FirstOrDefault(user => user.Id == selectedId)
                ?? Users.FirstOrDefault();
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            FeedbackMessage = "Impossible de joindre l’API. Vérifiez la connexion puis réessayez.";
        }
        catch (JsonException)
        {
            FeedbackMessage = "La réponse de l’API est invalide.";
        }
        catch (InvalidDataException)
        {
            FeedbackMessage = "La réponse de l’API est incomplète.";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SetSelectedUserStatusAsync(bool isActive)
    {
        if (SelectedUser is null || _authenticationApiClient is null || _accessToken is null)
        {
            FeedbackMessage = "Sélectionnez un utilisateur à activer ou désactiver.";
            return;
        }

        IsBusy = true;
        try
        {
            var updated = await _authenticationApiClient.SetUserStatusAsync(
                SelectedUser.Id,
                isActive,
                _accessToken);
            ReplaceUser(updated);
            FeedbackMessage = isActive
                ? $"Le compte « {updated.Login} » est activé."
                : $"Le compte « {updated.Login} » est désactivé.";
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            FeedbackMessage = "Impossible de joindre l’API. Vérifiez la connexion puis réessayez.";
        }
        catch (JsonException)
        {
            FeedbackMessage = "La réponse de l’API est invalide.";
        }
        catch (InvalidDataException)
        {
            FeedbackMessage = "La réponse de l’API est incomplète.";
        }
        finally
        {
            IsBusy = false;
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
