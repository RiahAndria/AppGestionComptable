using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;

    [ObservableProperty]
    private bool _isAuthenticated;

    public MainViewModel() : base("Gestion Financière", "Modules de gestion")
    {
        _currentPage = CreateDashboard();
    }

    public bool IsLoginVisible => !IsAuthenticated;

    public bool IsDashboardActive => CurrentPage is DashboardViewModel;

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
    private void Login() => IsAuthenticated = true;

    [RelayCommand]
    private void Logout() => IsAuthenticated = false;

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
    private void ShowUsersRoles() => CurrentPage = new AdminPageViewModel(AdminPage.UsersRoles);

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
        OnPropertyChanged(nameof(IsDashboardActive));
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
    }

    partial void OnIsAuthenticatedChanged(bool value)
    {
        OnPropertyChanged(nameof(IsLoginVisible));
    }

    private bool IsAdminPageActive(AdminPage page) =>
        CurrentPage is AdminPageViewModel adminPage && adminPage.Page == page;

    private bool IsBusinessPageActive(BusinessPage page) =>
        CurrentPage is BusinessPageViewModel businessPage && businessPage.Page == page;

    private bool IsFinancePageActive(FinancePage page) =>
        CurrentPage is FinancePageViewModel financePage && financePage.Page == page;

    private void ShowBusinessPage(BusinessPage page) =>
        CurrentPage = new BusinessPageViewModel(page);

    private void ShowFinancePage(FinancePage page) =>
        CurrentPage = new FinancePageViewModel(page, ShowFinancePage, ShowBusinessPage);

    private DashboardViewModel CreateDashboard() =>
        new(
            () => ShowBusinessPage(BusinessPage.InvoiceDetails),
            () => ShowBusinessPage(BusinessPage.TierDetails));
}
