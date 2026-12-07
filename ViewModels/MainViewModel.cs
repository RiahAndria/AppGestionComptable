using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using Npgsql;
using Stage.Services;

namespace Stage.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly HashSet<string> _manuallyExpandedGroups = [];
    private readonly DevelopmentDatabaseConnection? _databaseConnection;
    private readonly AuthenticationApiClient _authenticationApiClient;
    private HashSet<string> _roleCodes = new(StringComparer.OrdinalIgnoreCase);
    private IReadOnlyCollection<string>? _permissionCodes;
    private int? _currentUserId;
    private string? _accessToken;

    [ObservableProperty]
    private string _currentUserName = "Espace utilisateur";

    [ObservableProperty]
    private string _currentUserRole = "Compte connecté";

    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private bool _isCreatingAccount;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private bool _isAccessDenied;

    [ObservableProperty]
    private string _loginIdentifier = string.Empty;

    [ObservableProperty]
    private string _loginPassword = string.Empty;

    [ObservableProperty]
    private string _authenticationMessage = string.Empty;

    [ObservableProperty]
    private string _accountName = string.Empty;

    [ObservableProperty]
    private string _accountFirstName = string.Empty;

    [ObservableProperty]
    private string _accountLogin = string.Empty;

    [ObservableProperty]
    private string _accountEmail = string.Empty;

    [ObservableProperty]
    private string _accountPhone = string.Empty;

    [ObservableProperty]
    private ObservableCollection<AuthenticationApiClient.RoleAccount> _registrationRoles = [];

    [ObservableProperty]
    private ObservableCollection<AuthenticationApiClient.AccountingExercise> _accountingExercises = [];

    [ObservableProperty]
    private AuthenticationApiClient.AccountingExercise? _selectedAccountingExercise;

    [ObservableProperty]
    private string _accountingExercisesErrorMessage = string.Empty;

    [ObservableProperty]
    private AuthenticationApiClient.RoleAccount? _selectedAccountRole;

    [ObservableProperty]
    private string _accountPassword = string.Empty;

    [ObservableProperty]
    private string _accountPasswordConfirmation = string.Empty;

    [ObservableProperty]
    private string _databaseConnectionStatus = "Connexion à app_gestion_finance…";

    public MainViewModel(DevelopmentDatabaseConnection? databaseConnection = null)
        : this(databaseConnection, new AuthenticationApiClient())
    {
    }

    public MainViewModel(
        DevelopmentDatabaseConnection? databaseConnection,
        AuthenticationApiClient authenticationApiClient)
        : base("Gestion Financière", "Modules de gestion")
    {
        _databaseConnection = databaseConnection;
        _authenticationApiClient = authenticationApiClient;
        _currentPage = CreateDashboard();
        _currentPage.IsReadOnly = true;

        if (databaseConnection is not null)
        {
            _ = VerifyDatabaseConnectionAsync(databaseConnection);
        }
    }

    public bool IsDevelopmentDatabaseStatusVisible => _databaseConnection is not null;

    public bool IsAuthenticationVisible => !IsAuthenticated;

    public bool IsLoginVisible => IsAuthenticationVisible && !IsCreatingAccount;

    public bool IsAccountCreationVisible => IsAuthenticationVisible && IsCreatingAccount;

    public bool IsNotBusy => !IsBusy;

    public bool HasAuthenticationMessage => !string.IsNullOrWhiteSpace(AuthenticationMessage);

    public bool HasRegistrationRoles => RegistrationRoles.Count > 0;

    public bool HasAccountingExercises => AccountingExercises.Count > 0;

    public bool HasAccountingExercisesError => !string.IsNullOrWhiteSpace(AccountingExercisesErrorMessage);

    public string BreadcrumbCategory => CurrentPage switch
    {
        ProfilePageViewModel => "Compte utilisateur",
        DashboardViewModel => "Accueil",
        BusinessPageViewModel businessPage
            when businessPage.Page is BusinessPage.Clients or BusinessPage.Suppliers
                or BusinessPage.TierDetails or BusinessPage.Articles => "Tiers & Catalogue",
        BusinessPageViewModel => "Facturation",
        FacturationViewModel => "Facturation",
        ReglementsViewModel => "Paiements & Trésorerie",
        FinancePageViewModel financePage
            when financePage.Page is FinancePage.TreasuryAccounts or FinancePage.Payments
                or FinancePage.PaymentEntry or FinancePage.PaymentDetails
                or FinancePage.PaymentIncidents => "Paiements & Trésorerie",
        FinancePageViewModel => "Comptabilité",
        ComptabiliteViewModel => "Comptabilité",
        AdminPageViewModel => "Paramètres & Administration",
        _ => "Accueil"
    };

    public bool IsDashboardActive => CurrentPage is DashboardViewModel;

    public bool IsProfileActive => CurrentPage is ProfilePageViewModel;

    public bool IsDashboardCategoryActive => IsDashboardActive;

    public bool IsDashboardGroupExpanded =>
        IsDashboardCategoryActive || _manuallyExpandedGroups.Contains("dashboard");

    public bool IsDashboardGroupCollapsed => !IsDashboardGroupExpanded;

    public bool IsReferencesCategoryActive =>
        IsClientsActive || IsSuppliersActive || IsTierDetailsActive || IsArticlesActive;

    public bool IsReferencesGroupExpanded =>
        IsReferencesCategoryActive || _manuallyExpandedGroups.Contains("references");

    public bool IsReferencesGroupCollapsed => !IsReferencesGroupExpanded;

    public bool IsBillingCategoryActive =>
        IsFacturationActive || IsInvoiceEditorActive || IsInvoiceDetailsActive ||
        IsCreditNotesActive || IsAdvanceInvoicesActive || IsQuotesActive ||
        IsQuoteEditorActive || IsRecurringContractsActive;

    public bool IsBillingGroupExpanded =>
        IsBillingCategoryActive || _manuallyExpandedGroups.Contains("billing");

    public bool IsBillingGroupCollapsed => !IsBillingGroupExpanded;

    public bool IsTreasuryCategoryActive =>
        IsReglementsActive || IsTreasuryAccountsActive || IsPaymentsActive ||
        IsPaymentEntryActive || IsPaymentDetailsActive || IsPaymentIncidentsActive;

    public bool IsTreasuryGroupExpanded =>
        IsTreasuryCategoryActive || _manuallyExpandedGroups.Contains("treasury");

    public bool IsTreasuryGroupCollapsed => !IsTreasuryGroupExpanded;

    public bool IsAccountingCategoryActive =>
        IsComptabiliteActive || IsAccountPlanActive || IsJournalsActive ||
        IsAccountingEntriesActive || IsEntryEditorActive || IsEntryDetailsActive ||
        IsLettrageActive || IsStatementsActive;

    public bool IsAccountingGroupExpanded =>
        IsAccountingCategoryActive || _manuallyExpandedGroups.Contains("accounting");

    public bool IsAccountingGroupCollapsed => !IsAccountingGroupExpanded;

    public bool IsAdministrationCategoryActive =>
        IsStructureActive || IsUsersRolesActive || IsAuditActive ||
        IsFiscalPeriodsActive || IsNumberingActive || IsTaxesPaymentsActive;

    public bool IsAdministrationGroupExpanded =>
        IsAdministrationCategoryActive || _manuallyExpandedGroups.Contains("administration");

    public bool IsAdministrationGroupCollapsed => !IsAdministrationGroupExpanded;

    public bool IsFacturationActive => CurrentPage is FacturationViewModel;

    public bool IsReglementsActive => CurrentPage is ReglementsViewModel;

    public bool IsComptabiliteActive => CurrentPage is ComptabiliteViewModel;

    public bool IsStructureActive => IsAdminPageActive(AdminPage.Structure);

    public bool IsUsersRolesActive => IsAdminPageActive(AdminPage.UsersRoles);

    public bool IsAuditActive => IsAdminPageActive(AdminPage.Audit);

    public bool IsFiscalPeriodsActive => IsAdminPageActive(AdminPage.FiscalPeriods);

    public bool IsNumberingActive => IsAdminPageActive(AdminPage.Numbering);

    public bool IsTaxesPaymentsActive => IsAdminPageActive(AdminPage.TaxesPayments);

    public bool IsClientsActive => IsBusinessPageActive(BusinessPage.Clients);

    public bool IsSuppliersActive => IsBusinessPageActive(BusinessPage.Suppliers);

    public bool IsTierDetailsActive => IsBusinessPageActive(BusinessPage.TierDetails);

    public bool IsArticlesActive => IsBusinessPageActive(BusinessPage.Articles);

    public bool IsInvoiceEditorActive => IsBusinessPageActive(BusinessPage.InvoiceEditor);

    public bool IsInvoiceDetailsActive => IsBusinessPageActive(BusinessPage.InvoiceDetails);

    public bool IsCreditNotesActive => IsBusinessPageActive(BusinessPage.CreditNotes);

    public bool IsAdvanceInvoicesActive => IsBusinessPageActive(BusinessPage.AdvanceInvoices);

    public bool IsQuotesActive => IsBusinessPageActive(BusinessPage.Quotes);

    public bool IsQuoteEditorActive => IsBusinessPageActive(BusinessPage.QuoteEditor);

    public bool IsRecurringContractsActive => IsBusinessPageActive(BusinessPage.RecurringContracts);

    public bool IsTreasuryAccountsActive => IsFinancePageActive(FinancePage.TreasuryAccounts);

    public bool IsPaymentsActive => IsFinancePageActive(FinancePage.Payments);

    public bool IsPaymentEntryActive => IsFinancePageActive(FinancePage.PaymentEntry);

    public bool IsPaymentDetailsActive => IsFinancePageActive(FinancePage.PaymentDetails);

    public bool IsPaymentIncidentsActive => IsFinancePageActive(FinancePage.PaymentIncidents);

    public bool IsAccountPlanActive => IsFinancePageActive(FinancePage.AccountPlan);

    public bool IsJournalsActive => IsFinancePageActive(FinancePage.Journals);

    public bool IsAccountingEntriesActive => IsFinancePageActive(FinancePage.AccountingEntries);

    public bool IsEntryEditorActive => IsFinancePageActive(FinancePage.EntryEditor);

    public bool IsEntryDetailsActive => IsFinancePageActive(FinancePage.EntryDetails);

    public bool IsLettrageActive => IsFinancePageActive(FinancePage.Lettrage);

    public bool IsStatementsActive => IsFinancePageActive(FinancePage.Statements);

    public bool CanOpenDashboard => HasAccess(AppFeature.Dashboard);

    public bool IsDashboardLocked => !CanOpenDashboard;

    public bool CanOpenClients => HasAccess(AppFeature.ClientsSuppliers);

    public bool IsClientsLocked => !CanOpenClients;

    public bool CanOpenSuppliers => HasAccess(AppFeature.ClientsSuppliers);

    public bool IsSuppliersLocked => !CanOpenSuppliers;

    public bool CanOpenArticles => HasAccess(AppFeature.Catalogue);

    public bool IsArticlesLocked => !CanOpenArticles;

    public bool CanOpenInvoices => HasAccess(AppFeature.Invoices);

    public bool IsInvoicesLocked => !CanOpenInvoices;

    public bool CanOpenCreditNotes => HasAccess(AppFeature.CreditNotesAndAdvances);

    public bool IsCreditNotesLocked => !CanOpenCreditNotes;

    public bool CanOpenAdvanceInvoices => HasAccess(AppFeature.CreditNotesAndAdvances);

    public bool IsAdvanceInvoicesLocked => !CanOpenAdvanceInvoices;

    public bool CanOpenQuotes => HasAccess(AppFeature.QuotesAndRecurringContracts);

    public bool IsQuotesLocked => !CanOpenQuotes;

    public bool CanOpenRecurringContracts => HasAccess(AppFeature.QuotesAndRecurringContracts);

    public bool IsRecurringContractsLocked => !CanOpenRecurringContracts;

    public bool CanOpenTreasuryAccounts => HasAccess(AppFeature.TreasuryAccounts);

    public bool IsTreasuryAccountsLocked => !CanOpenTreasuryAccounts;

    public bool CanOpenPayments => HasAccess(AppFeature.Payments);

    public bool IsPaymentsLocked => !CanOpenPayments;

    public bool CanOpenPaymentIncidents => HasAccess(AppFeature.PaymentIncidents);

    public bool IsPaymentIncidentsLocked => !CanOpenPaymentIncidents;

    public bool CanOpenAccountPlan => HasAccess(AppFeature.AccountPlan);

    public bool IsAccountPlanLocked => !CanOpenAccountPlan;

    public bool CanOpenJournals => HasAccess(AppFeature.Journals);

    public bool IsJournalsLocked => !CanOpenJournals;

    public bool CanOpenAccountingEntries => HasAccess(AppFeature.AccountingEntries);

    public bool IsAccountingEntriesLocked => !CanOpenAccountingEntries;

    public bool CanOpenLettrage => HasAccess(AppFeature.Reconciliation);

    public bool IsLettrageLocked => !CanOpenLettrage;

    public bool CanOpenStatements => HasAccess(AppFeature.Statements);

    public bool IsStatementsLocked => !CanOpenStatements;

    public bool CanOpenStructure => HasAccess(AppFeature.Structure);

    public bool IsStructureLocked => !CanOpenStructure;

    public bool CanOpenUsersRoles =>
        HasAccess(AppFeature.UsersRoles) || RoleAccessPolicy.CanManageRoles(_roleCodes);

    public bool IsUsersRolesLocked => !CanOpenUsersRoles;

    public bool CanOpenAudit => HasAccess(AppFeature.Audit);

    public bool IsAuditLocked => !CanOpenAudit;

    public bool CanOpenFiscalPeriods => HasAccess(AppFeature.FiscalPeriods);

    public bool IsFiscalPeriodsLocked => !CanOpenFiscalPeriods;

    public bool CanOpenNumbering => HasAccess(AppFeature.Numbering);

    public bool IsNumberingLocked => !CanOpenNumbering;

    public bool CanOpenTaxesPayments =>
        RoleAccessPolicy.GetTaxesPaymentsAccess(_roleCodes, _permissionCodes) != PageAccess.Denied;

    public bool IsTaxesPaymentsLocked => !CanOpenTaxesPayments;

    [RelayCommand]
    private async Task LoginAsync()
    {
        AuthenticationMessage = string.Empty;
        if (string.IsNullOrWhiteSpace(LoginIdentifier) || string.IsNullOrWhiteSpace(LoginPassword))
        {
            AuthenticationMessage = "Saisissez votre identifiant et votre mot de passe.";
            return;
        }

        IsBusy = true;
        try
        {
            var session = await _authenticationApiClient.LoginAsync(
                LoginIdentifier.Trim(),
                LoginPassword);
            var roleCodes = session.User.Roles;
            _permissionCodes = session.User.Permissions;
            if (roleCodes is null || roleCodes.Count == 0)
            {
                var currentUser = await _authenticationApiClient.GetCurrentUserAsync(
                    session.AccessToken);
                roleCodes = currentUser.Roles;
                _permissionCodes ??= currentUser.Permissions;
            }

            if (roleCodes is null || roleCodes.Count == 0)
            {
                throw new InvalidDataException(
                    "L’API n’a retourné aucun rôle pour ce compte. Vérifiez son attribution dans la base de données.");
            }

            _accessToken = session.AccessToken;
            _currentUserId = session.User.Id;
            _roleCodes = new HashSet<string>(roleCodes, StringComparer.OrdinalIgnoreCase);
            await LoadAccountingExercisesAsync(preferOpen: true);
            CurrentUserName = string.Join(" ", new[] { session.User.FirstName, session.User.Name }
                    .Where(value => !string.IsNullOrWhiteSpace(value)));
            if (string.IsNullOrWhiteSpace(CurrentUserName))
            {
                CurrentUserName = session.User.Login;
            }
            CurrentUserRole = FormatRoleLabels(roleCodes);
            NotifyNavigationAccessProperties();
            NavigateToPage(AppFeature.Dashboard, CreateDashboard);
            IsAuthenticated = true;
            IsCreatingAccount = false;
            LoginPassword = string.Empty;
        }
        catch (AuthenticationApiException exception)
        {
            AuthenticationMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            AuthenticationMessage =
                "Impossible de joindre le serveur. Vérifiez que l’API est démarrée et que son adresse est correcte.";
        }
        catch (JsonException)
        {
            AuthenticationMessage = "La réponse du serveur est invalide. Réessayez plus tard.";
        }
        catch (InvalidDataException exception)
        {
            AuthenticationMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ShowAccountCreationAsync()
    {
        AuthenticationMessage = string.Empty;
        IsCreatingAccount = true;
        IsBusy = true;
        try
        {
            var selectedRoleId = SelectedAccountRole?.Id;
            RegistrationRoles = new ObservableCollection<AuthenticationApiClient.RoleAccount>(
                await _authenticationApiClient.GetRegistrationRolesAsync());
            SelectedAccountRole = RegistrationRoles.FirstOrDefault(role => role.Id == selectedRoleId)
                ?? RegistrationRoles.FirstOrDefault();
            if (!HasRegistrationRoles)
            {
                AuthenticationMessage = "Aucun rôle métier n’est actuellement disponible pour l’inscription.";
            }
        }
        catch (AuthenticationApiException exception)
        {
            AuthenticationMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            AuthenticationMessage =
                "Impossible de charger les rôles. Vérifiez que l’API est démarrée et que son adresse est correcte.";
        }
        catch (JsonException)
        {
            AuthenticationMessage = "La liste des rôles retournée par le serveur est invalide.";
        }
        catch (InvalidDataException exception)
        {
            AuthenticationMessage = exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void BackToLogin()
    {
        AuthenticationMessage = string.Empty;
        IsCreatingAccount = false;
    }

    [RelayCommand]
    private async Task CreateAccountAsync()
    {
        AuthenticationMessage = string.Empty;
        var login = AccountLogin.Trim();
        var name = AccountName.Trim();
        var email = AccountEmail.Trim();
        var phone = AccountPhone.Trim();

        if (login.Length is < 3 or > 50)
        {
            AuthenticationMessage = "L’identifiant doit contenir entre 3 et 50 caractères.";
            return;
        }

        if (name.Length is < 1 or > 80 || AccountFirstName.Trim().Length > 80)
        {
            AuthenticationMessage = "Le nom est obligatoire et chaque nom doit contenir au plus 80 caractères.";
            return;
        }

        if (email.Length > 150 || (email.Length > 0 && !MailAddress.TryCreate(email, out _)))
        {
            AuthenticationMessage = "Saisissez une adresse e-mail valide de 150 caractères maximum.";
            return;
        }

        if (phone.Length > 20)
        {
            AuthenticationMessage = "Le numéro de téléphone ne peut pas dépasser 20 caractères.";
            return;
        }

        if (AccountPassword.Length is < 12 or > 256)
        {
            AuthenticationMessage = "Le mot de passe doit contenir entre 12 et 256 caractères.";
            return;
        }

        if (!string.Equals(AccountPassword, AccountPasswordConfirmation, StringComparison.Ordinal))
        {
            AuthenticationMessage = "La confirmation du mot de passe ne correspond pas.";
            return;
        }

        if (SelectedAccountRole is null
            || !RegistrationRoles.Any(role => role.Id == SelectedAccountRole.Id))
        {
            AuthenticationMessage = "Choisissez un rôle métier disponible dans la liste.";
            return;
        }

        IsBusy = true;
        try
        {
            await _authenticationApiClient.RegisterAsync(
                new AuthenticationApiClient.CreateUserRequest(
                    login,
                    name,
                    string.IsNullOrWhiteSpace(AccountFirstName) ? null : AccountFirstName.Trim(),
                    string.IsNullOrWhiteSpace(email) ? null : email,
                    string.IsNullOrWhiteSpace(phone) ? null : phone,
                    AccountPassword,
                    SelectedAccountRole.Id));

            LoginIdentifier = login;
            LoginPassword = string.Empty;
            AccountPassword = string.Empty;
            AccountPasswordConfirmation = string.Empty;
            AccountName = string.Empty;
            AccountFirstName = string.Empty;
            AccountEmail = string.Empty;
            AccountPhone = string.Empty;
            IsCreatingAccount = false;
            AuthenticationMessage =
                "Compte créé. Un administrateur doit l’activer avant votre première connexion.";
        }
        catch (AuthenticationApiException exception)
        {
            AuthenticationMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            AuthenticationMessage =
                "Impossible de joindre le serveur. Vérifiez que l’API est démarrée et que son adresse est correcte.";
        }
        catch (JsonException)
        {
            AuthenticationMessage = "La réponse du serveur est invalide. Réessayez plus tard.";
        }
        catch (InvalidDataException)
        {
            AuthenticationMessage = "La réponse du serveur est incomplète. Réessayez plus tard.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        var accessToken = _accessToken;
        _accessToken = null;
        _currentUserId = null;
        _roleCodes.Clear();
        _permissionCodes = null;
        AccountingExercises = [];
        SelectedAccountingExercise = null;
        AccountingExercisesErrorMessage = string.Empty;
        CurrentUserName = "Espace utilisateur";
        CurrentUserRole = "Compte déconnecté";
        NotifyNavigationAccessProperties();
        IsAccessDenied = false;
        IsAuthenticated = false;
        IsCreatingAccount = false;
        LoginPassword = string.Empty;
        AuthenticationMessage = string.Empty;

        if (accessToken is null)
        {
            return;
        }

        try
        {
            await _authenticationApiClient.LogoutAsync(accessToken);
        }
        catch (AuthenticationApiException)
        {
            AuthenticationMessage =
                "La session a été fermée sur cet appareil, mais sa révocation par le serveur a échoué.";
        }
        catch (HttpRequestException)
        {
            AuthenticationMessage =
                "La session a été fermée sur cet appareil, mais sa révocation par le serveur a échoué.";
        }
    }

    private Task LogoutAfterAccountDeletionAsync()
        => FinishLocalLogoutAsync(
            "Le compte est désactivé; son anonymisation interviendra dans 30 jours.");

    private Task LogoutAfterPasswordResetAsync()
        => FinishLocalLogoutAsync("Votre mot de passe a été modifié. Reconnectez-vous.");

    private Task FinishLocalLogoutAsync(string message)
    {
        _accessToken = null;
        _currentUserId = null;
        _roleCodes.Clear();
        _permissionCodes = null;
        AccountingExercises = [];
        SelectedAccountingExercise = null;
        AccountingExercisesErrorMessage = string.Empty;
        NotifyNavigationAccessProperties();
        IsAccessDenied = false;
        IsAuthenticated = false;
        IsCreatingAccount = false;
        LoginPassword = string.Empty;
        LoginIdentifier = string.Empty;
        AuthenticationMessage = message;
        CurrentUserName = "Espace utilisateur";
        CurrentUserRole = "Compte déconnecté";
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void ShowProfile()
    {
        if (_accessToken is null)
        {
            AuthenticationMessage = "Votre session n’est pas valide. Reconnectez-vous.";
            return;
        }

        NavigateToPage(
            AppFeature.Profile,
            () => new ProfilePageViewModel(
                _authenticationApiClient,
                _accessToken,
                LogoutAsync,
                LogoutAfterAccountDeletionAsync));
    }

    [RelayCommand]
    private void DismissAccessDenied() => IsAccessDenied = false;

    [RelayCommand]
    private void ToggleDashboardGroup() => ToggleGroup("dashboard", IsDashboardCategoryActive);

    [RelayCommand]
    private void ToggleReferencesGroup() => ToggleGroup("references", IsReferencesCategoryActive);

    [RelayCommand]
    private void ToggleBillingGroup() => ToggleGroup("billing", IsBillingCategoryActive);

    [RelayCommand]
    private void ToggleTreasuryGroup() => ToggleGroup("treasury", IsTreasuryCategoryActive);

    [RelayCommand]
    private void ToggleAccountingGroup() => ToggleGroup("accounting", IsAccountingCategoryActive);

    [RelayCommand]
    private void ToggleAdministrationGroup() =>
        ToggleGroup("administration", IsAdministrationCategoryActive);

    [RelayCommand]
    private void ShowDashboard() => NavigateToPage(AppFeature.Dashboard, CreateDashboard);

    [RelayCommand]
    private void ShowFacturation() =>
        NavigateToPage(
            AppFeature.Invoices,
            () => new FacturationViewModel(() => ShowBusinessPage(BusinessPage.InvoiceEditor)));

    [RelayCommand]
    private void ShowReglements() =>
        NavigateToPage(AppFeature.Payments, () => new ReglementsViewModel());

    [RelayCommand]
    private void ShowComptabilite() =>
        NavigateToPage(AppFeature.AccountPlan, () => new ComptabiliteViewModel());

    [RelayCommand]
    private void ShowStructure() => ShowAdminPage(AdminPage.Structure);

    [RelayCommand]
    private void ShowUsersRoles() => ShowAdminPage(AdminPage.UsersRoles);

    [RelayCommand]
    private void ShowAudit() => ShowAdminPage(AdminPage.Audit);

    [RelayCommand]
    private void ShowFiscalPeriods() => ShowAdminPage(AdminPage.FiscalPeriods);

    [RelayCommand]
    private void ShowNumbering() => ShowAdminPage(AdminPage.Numbering);

    [RelayCommand]
    private void ShowTaxesPayments() => ShowAdminPage(AdminPage.TaxesPayments);

    [RelayCommand]
    private void ShowClients() => ShowBusinessPage(BusinessPage.Clients);

    [RelayCommand]
    private void ShowSuppliers() => ShowBusinessPage(BusinessPage.Suppliers);

    [RelayCommand]
    private void ShowTierDetails() => ShowBusinessPage(BusinessPage.TierDetails);

    [RelayCommand]
    private void ShowArticles() => ShowBusinessPage(BusinessPage.Articles);

    [RelayCommand]
    private void ShowInvoiceEditor() => ShowBusinessPage(BusinessPage.InvoiceEditor);

    [RelayCommand]
    private void ShowInvoiceDetails() => ShowBusinessPage(BusinessPage.InvoiceDetails);

    [RelayCommand]
    private void ShowCreditNotes() => ShowBusinessPage(BusinessPage.CreditNotes);

    [RelayCommand]
    private void ShowAdvanceInvoices() => ShowBusinessPage(BusinessPage.AdvanceInvoices);

    [RelayCommand]
    private void ShowQuotes() => ShowBusinessPage(BusinessPage.Quotes);

    [RelayCommand]
    private void ShowQuoteEditor() => ShowBusinessPage(BusinessPage.QuoteEditor);

    [RelayCommand]
    private void ShowRecurringContracts() => ShowBusinessPage(BusinessPage.RecurringContracts);

    [RelayCommand]
    private void ShowTreasuryAccounts() => ShowFinancePage(FinancePage.TreasuryAccounts);

    [RelayCommand]
    private void ShowPayments() => ShowFinancePage(FinancePage.Payments);

    [RelayCommand]
    private void ShowPaymentEntry() => ShowFinancePage(FinancePage.PaymentEntry);

    [RelayCommand]
    private void ShowPaymentDetails() => ShowFinancePage(FinancePage.PaymentDetails);

    [RelayCommand]
    private void ShowPaymentIncidents() => ShowFinancePage(FinancePage.PaymentIncidents);

    [RelayCommand]
    private void ShowAccountPlan() => ShowFinancePage(FinancePage.AccountPlan);

    [RelayCommand]
    private void ShowJournals() => ShowFinancePage(FinancePage.Journals);

    [RelayCommand]
    private void ShowAccountingEntries() => ShowFinancePage(FinancePage.AccountingEntries);

    [RelayCommand]
    private void ShowEntryEditor() => ShowFinancePage(FinancePage.EntryEditor);

    [RelayCommand]
    private void ShowEntryDetails() => ShowFinancePage(FinancePage.EntryDetails);

    [RelayCommand]
    private void ShowLettrage() => ShowFinancePage(FinancePage.Lettrage);

    [RelayCommand]
    private void ShowStatements() => ShowFinancePage(FinancePage.Statements);

    partial void OnCurrentPageChanged(ViewModelBase value)
    {
        _manuallyExpandedGroups.Clear();
        OnPropertyChanged(nameof(BreadcrumbCategory));
        OnPropertyChanged(nameof(IsDashboardActive));
        OnPropertyChanged(nameof(IsProfileActive));
        OnPropertyChanged(nameof(IsFacturationActive));
        OnPropertyChanged(nameof(IsReglementsActive));
        OnPropertyChanged(nameof(IsComptabiliteActive));
        OnPropertyChanged(nameof(IsStructureActive));
        OnPropertyChanged(nameof(IsUsersRolesActive));
        OnPropertyChanged(nameof(IsAuditActive));
        OnPropertyChanged(nameof(IsFiscalPeriodsActive));
        OnPropertyChanged(nameof(IsNumberingActive));
        OnPropertyChanged(nameof(IsTaxesPaymentsActive));
        OnPropertyChanged(nameof(IsClientsActive));
        OnPropertyChanged(nameof(IsSuppliersActive));
        OnPropertyChanged(nameof(IsTierDetailsActive));
        OnPropertyChanged(nameof(IsArticlesActive));
        OnPropertyChanged(nameof(IsInvoiceEditorActive));
        OnPropertyChanged(nameof(IsInvoiceDetailsActive));
        OnPropertyChanged(nameof(IsCreditNotesActive));
        OnPropertyChanged(nameof(IsAdvanceInvoicesActive));
        OnPropertyChanged(nameof(IsQuotesActive));
        OnPropertyChanged(nameof(IsQuoteEditorActive));
        OnPropertyChanged(nameof(IsRecurringContractsActive));
        OnPropertyChanged(nameof(IsTreasuryAccountsActive));
        OnPropertyChanged(nameof(IsPaymentsActive));
        OnPropertyChanged(nameof(IsPaymentEntryActive));
        OnPropertyChanged(nameof(IsPaymentDetailsActive));
        OnPropertyChanged(nameof(IsPaymentIncidentsActive));
        OnPropertyChanged(nameof(IsAccountPlanActive));
        OnPropertyChanged(nameof(IsJournalsActive));
        OnPropertyChanged(nameof(IsAccountingEntriesActive));
        OnPropertyChanged(nameof(IsEntryEditorActive));
        OnPropertyChanged(nameof(IsEntryDetailsActive));
        OnPropertyChanged(nameof(IsLettrageActive));
        OnPropertyChanged(nameof(IsStatementsActive));
        NotifyNavigationGroupProperties();
    }

    partial void OnIsAuthenticatedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsAuthenticationVisible));
        OnPropertyChanged(nameof(IsLoginVisible));
        OnPropertyChanged(nameof(IsAccountCreationVisible));
    }

    partial void OnIsCreatingAccountChanged(bool value)
    {
        OnPropertyChanged(nameof(IsLoginVisible));
        OnPropertyChanged(nameof(IsAccountCreationVisible));
    }

    partial void OnIsBusyChanged(bool value) =>
        OnPropertyChanged(nameof(IsNotBusy));

    partial void OnAuthenticationMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasAuthenticationMessage));

    private bool IsAdminPageActive(AdminPage page) =>
        CurrentPage is AdminPageViewModel adminPage && adminPage.Page == page;

    private bool IsBusinessPageActive(BusinessPage page) =>
        CurrentPage is BusinessPageViewModel businessPage && businessPage.Page == page;

    private bool IsFinancePageActive(FinancePage page) =>
        CurrentPage is FinancePageViewModel financePage && financePage.Page == page;

    private void ShowBusinessPage(BusinessPage page) =>
        NavigateToPage(
            RoleAccessPolicy.GetFeature(page),
            () => new BusinessPageViewModel(page, ShowBusinessPage));

    private async Task VerifyDatabaseConnectionAsync(DevelopmentDatabaseConnection databaseConnection)
    {
        try
        {
            await databaseConnection.VerifyConnectionAsync();
            DatabaseConnectionStatus = "Base locale connectée (développement)";
        }
        catch (NpgsqlException exception)
        {
            DatabaseConnectionStatus = "Connexion DB échouée — vérifier APP_GESTION_FINANCE_*";
            Debug.WriteLine($"Connexion PostgreSQL app_gestion_finance impossible: {exception}");
        }
    }

    private void ShowFinancePage(FinancePage page) =>
        NavigateToPage(
            RoleAccessPolicy.GetFeature(page),
            () => new FinancePageViewModel(
                page,
                ShowFinancePage,
                ShowBusinessPage,
                RoleAccessPolicy.CanReverseAccountingEntries(_roleCodes, _permissionCodes)));

    private void ShowAdminPage(AdminPage page)
    {
        var access = page == AdminPage.TaxesPayments
            ? RoleAccessPolicy.GetTaxesPaymentsAccess(_roleCodes, _permissionCodes)
            : RoleAccessPolicy.GetAccess(
                _roleCodes, RoleAccessPolicy.GetFeature(page), _permissionCodes);
        if (page == AdminPage.UsersRoles && RoleAccessPolicy.CanManageRoles(_roleCodes))
        {
            access = PageAccess.Full;
        }
        if (access == PageAccess.Denied)
        {
            IsAccessDenied = true;
            return;
        }

        IsAccessDenied = false;
        CurrentPage = new AdminPageViewModel(
            page,
            page is AdminPage.UsersRoles or AdminPage.FiscalPeriods ? _authenticationApiClient : null,
            page is AdminPage.UsersRoles or AdminPage.FiscalPeriods ? _accessToken : null,
            _roleCodes,
            _permissionCodes,
            _currentUserId,
            LogoutAfterPasswordResetAsync,
            LogoutAfterAccountDeletionAsync,
            page == AdminPage.FiscalPeriods ? RefreshAccountingExercisesFromFiscalPageAsync : null);
    }

    private void NavigateToPage(AppFeature feature, Func<ViewModelBase> createPage)
    {
        var access = RoleAccessPolicy.GetAccess(_roleCodes, feature, _permissionCodes);
        if (access == PageAccess.Denied)
        {
            IsAccessDenied = true;
            return;
        }

        IsAccessDenied = false;
        var page = createPage();
        if (page is not AdminPageViewModel)
        {
            page.IsReadOnly = access == PageAccess.ReadOnly;
        }

        CurrentPage = page;
    }

    private bool HasAccess(AppFeature feature) =>
        RoleAccessPolicy.GetAccess(_roleCodes, feature, _permissionCodes) != PageAccess.Denied;

    private static string FormatRoleLabels(IEnumerable<string> roleCodes)
    {
        var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["ADMIN"] = "Administrateur",
            ["CHEF_COMPTABLE"] = "Chef comptable",
            ["COMPTABLE"] = "Comptable",
            ["AGENT_FACTURATION"] = "Agent de facturation",
            ["TRESORIER"] = "Trésorier",
            ["DIRECTION"] = "Direction",
            ["AUDITEUR"] = "Auditeur"
        };
        return string.Join(", ", roleCodes.Select(code =>
            labels.TryGetValue(code, out var label) ? label : code.Replace('_', ' ')));
    }

    private void NotifyNavigationAccessProperties()
    {
        OnPropertyChanged(nameof(CanOpenDashboard));
        OnPropertyChanged(nameof(IsDashboardLocked));
        OnPropertyChanged(nameof(CanOpenClients));
        OnPropertyChanged(nameof(IsClientsLocked));
        OnPropertyChanged(nameof(CanOpenSuppliers));
        OnPropertyChanged(nameof(IsSuppliersLocked));
        OnPropertyChanged(nameof(CanOpenArticles));
        OnPropertyChanged(nameof(IsArticlesLocked));
        OnPropertyChanged(nameof(CanOpenInvoices));
        OnPropertyChanged(nameof(IsInvoicesLocked));
        OnPropertyChanged(nameof(CanOpenCreditNotes));
        OnPropertyChanged(nameof(IsCreditNotesLocked));
        OnPropertyChanged(nameof(CanOpenAdvanceInvoices));
        OnPropertyChanged(nameof(IsAdvanceInvoicesLocked));
        OnPropertyChanged(nameof(CanOpenQuotes));
        OnPropertyChanged(nameof(IsQuotesLocked));
        OnPropertyChanged(nameof(CanOpenRecurringContracts));
        OnPropertyChanged(nameof(IsRecurringContractsLocked));
        OnPropertyChanged(nameof(CanOpenTreasuryAccounts));
        OnPropertyChanged(nameof(IsTreasuryAccountsLocked));
        OnPropertyChanged(nameof(CanOpenPayments));
        OnPropertyChanged(nameof(IsPaymentsLocked));
        OnPropertyChanged(nameof(CanOpenPaymentIncidents));
        OnPropertyChanged(nameof(IsPaymentIncidentsLocked));
        OnPropertyChanged(nameof(CanOpenAccountPlan));
        OnPropertyChanged(nameof(IsAccountPlanLocked));
        OnPropertyChanged(nameof(CanOpenJournals));
        OnPropertyChanged(nameof(IsJournalsLocked));
        OnPropertyChanged(nameof(CanOpenAccountingEntries));
        OnPropertyChanged(nameof(IsAccountingEntriesLocked));
        OnPropertyChanged(nameof(CanOpenLettrage));
        OnPropertyChanged(nameof(IsLettrageLocked));
        OnPropertyChanged(nameof(CanOpenStatements));
        OnPropertyChanged(nameof(IsStatementsLocked));
        OnPropertyChanged(nameof(CanOpenStructure));
        OnPropertyChanged(nameof(IsStructureLocked));
        OnPropertyChanged(nameof(CanOpenUsersRoles));
        OnPropertyChanged(nameof(IsUsersRolesLocked));
        OnPropertyChanged(nameof(CanOpenAudit));
        OnPropertyChanged(nameof(IsAuditLocked));
        OnPropertyChanged(nameof(CanOpenFiscalPeriods));
        OnPropertyChanged(nameof(IsFiscalPeriodsLocked));
        OnPropertyChanged(nameof(CanOpenNumbering));
        OnPropertyChanged(nameof(IsNumberingLocked));
        OnPropertyChanged(nameof(CanOpenTaxesPayments));
        OnPropertyChanged(nameof(IsTaxesPaymentsLocked));
    }

    private void ToggleGroup(string group, bool isActive)
    {
        if (isActive)
        {
            return;
        }

        if (!_manuallyExpandedGroups.Add(group))
        {
            _manuallyExpandedGroups.Remove(group);
        }

        NotifyNavigationGroupProperties();
    }

    private void NotifyNavigationGroupProperties()
    {
        OnPropertyChanged(nameof(IsDashboardCategoryActive));
        OnPropertyChanged(nameof(IsDashboardGroupExpanded));
        OnPropertyChanged(nameof(IsDashboardGroupCollapsed));
        OnPropertyChanged(nameof(IsReferencesCategoryActive));
        OnPropertyChanged(nameof(IsReferencesGroupExpanded));
        OnPropertyChanged(nameof(IsReferencesGroupCollapsed));
        OnPropertyChanged(nameof(IsBillingCategoryActive));
        OnPropertyChanged(nameof(IsBillingGroupExpanded));
        OnPropertyChanged(nameof(IsBillingGroupCollapsed));
        OnPropertyChanged(nameof(IsTreasuryCategoryActive));
        OnPropertyChanged(nameof(IsTreasuryGroupExpanded));
        OnPropertyChanged(nameof(IsTreasuryGroupCollapsed));
        OnPropertyChanged(nameof(IsAccountingCategoryActive));
        OnPropertyChanged(nameof(IsAccountingGroupExpanded));
        OnPropertyChanged(nameof(IsAccountingGroupCollapsed));
        OnPropertyChanged(nameof(IsAdministrationCategoryActive));
        OnPropertyChanged(nameof(IsAdministrationGroupExpanded));
        OnPropertyChanged(nameof(IsAdministrationGroupCollapsed));
    }

    private DashboardViewModel CreateDashboard() =>
        new(
            () => ShowBusinessPage(BusinessPage.InvoiceDetails),
            () => ShowBusinessPage(BusinessPage.TierDetails));

    private Task RefreshAccountingExercisesFromFiscalPageAsync() =>
        LoadAccountingExercisesAsync(preferOpen: true);

    private async Task LoadAccountingExercisesAsync(bool preferOpen)
    {
        if (string.IsNullOrWhiteSpace(_accessToken))
        {
            AccountingExercises = [];
            SelectedAccountingExercise = null;
            return;
        }

        var selectedId = SelectedAccountingExercise?.Id;
        AccountingExercisesErrorMessage = string.Empty;
        try
        {
            var exercises = await _authenticationApiClient.GetAccountingExercisesAsync(_accessToken);
            AccountingExercises = new ObservableCollection<AuthenticationApiClient.AccountingExercise>(exercises);
            SelectedAccountingExercise = (!preferOpen && selectedId is not null
                    ? exercises.FirstOrDefault(exercise => exercise.Id == selectedId)
                    : null)
                ?? exercises.FirstOrDefault(exercise => exercise.Status == "OUVERT");
        }
        catch (AuthenticationApiException exception)
        {
            AccountingExercisesErrorMessage = $"GET /api/accounting/exercises a échoué : {exception.Message}";
            Debug.WriteLine(AccountingExercisesErrorMessage);
        }
        catch (HttpRequestException exception)
        {
            AccountingExercisesErrorMessage =
                $"GET /api/accounting/exercises : erreur réseau — {exception.Message}";
            Debug.WriteLine(exception);
        }
        catch (JsonException exception)
        {
            AccountingExercisesErrorMessage =
                $"GET /api/accounting/exercises : réponse JSON invalide ({exception.Message})";
            Debug.WriteLine(exception);
        }
        catch (InvalidDataException exception)
        {
            AccountingExercisesErrorMessage = $"GET /api/accounting/exercises : {exception.Message}";
            Debug.WriteLine(exception);
        }
    }

    partial void OnRegistrationRolesChanged(
        ObservableCollection<AuthenticationApiClient.RoleAccount> value) =>
        OnPropertyChanged(nameof(HasRegistrationRoles));

    partial void OnAccountingExercisesChanged(
        ObservableCollection<AuthenticationApiClient.AccountingExercise> value) =>
        OnPropertyChanged(nameof(HasAccountingExercises));

    partial void OnAccountingExercisesErrorMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasAccountingExercisesError));
}
