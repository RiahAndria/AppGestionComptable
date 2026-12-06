using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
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
    private string? _accessToken;

    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private bool _isCreatingAccount;

    [ObservableProperty]
    private bool _isBusy;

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
            _accessToken = session.AccessToken;
            CurrentPage = CreateDashboard();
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
    private void ShowAccountCreation()
    {
        AuthenticationMessage = string.Empty;
        IsCreatingAccount = true;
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
                    AccountPassword));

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

    [RelayCommand]
    private void ShowProfile()
    {
        if (_accessToken is null)
        {
            AuthenticationMessage = "Votre session n’est pas valide. Reconnectez-vous.";
            return;
        }

        CurrentPage = new ProfilePageViewModel(
            _authenticationApiClient,
            _accessToken,
            LogoutAsync);
    }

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
    private void ShowDashboard() => CurrentPage = CreateDashboard();

    [RelayCommand]
    private void ShowFacturation() =>
        CurrentPage = new FacturationViewModel(() => ShowBusinessPage(BusinessPage.InvoiceEditor));

    [RelayCommand]
    private void ShowReglements() => CurrentPage = new ReglementsViewModel();

    [RelayCommand]
    private void ShowComptabilite() => CurrentPage = new ComptabiliteViewModel();

    [RelayCommand]
    private void ShowStructure() => CurrentPage = new AdminPageViewModel(AdminPage.Structure);

    [RelayCommand]
    private void ShowUsersRoles() =>
        CurrentPage = new AdminPageViewModel(
            AdminPage.UsersRoles,
            _authenticationApiClient,
            _accessToken);

    [RelayCommand]
    private void ShowAudit() => CurrentPage = new AdminPageViewModel(AdminPage.Audit);

    [RelayCommand]
    private void ShowFiscalPeriods() => CurrentPage = new AdminPageViewModel(AdminPage.FiscalPeriods);

    [RelayCommand]
    private void ShowNumbering() => CurrentPage = new AdminPageViewModel(AdminPage.Numbering);

    [RelayCommand]
    private void ShowTaxesPayments() => CurrentPage = new AdminPageViewModel(AdminPage.TaxesPayments);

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
        CurrentPage = new BusinessPageViewModel(page, ShowBusinessPage);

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
        CurrentPage = new FinancePageViewModel(page, ShowFinancePage, ShowBusinessPage);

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
}
