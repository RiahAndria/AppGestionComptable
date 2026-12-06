using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public enum BusinessPage
{
    Clients,
    Suppliers,
    TierDetails,
    Articles,
    InvoiceEditor,
    InvoiceDetails,
    CreditNotes,
    AdvanceInvoices,
    Quotes,
    QuoteEditor,
    RecurringContracts
}

public sealed record TierListRow(
    string Code,
    string Name,
    string Email,
    string Phone,
    string CreditLimit,
    string DeliveryLeadTime,
    string Balance,
    string Status,
    string BlockStatus);

public partial class BusinessPageViewModel : ViewModelBase
{
    private readonly Action<BusinessPage> _navigateToPage;

    [ObservableProperty]
    private TierListRow? _selectedTier;

    [ObservableProperty]
    private string _selectedTab = "general";

    [ObservableProperty]
    private string _selectedStatusFilter = "all";

    [ObservableProperty]
    private string _selectedArticleType = "all";

    [ObservableProperty]
    private string _selectedArticleTab = "articles";

    [ObservableProperty]
    private string _clientSearchText = string.Empty;

    [ObservableProperty]
    private string _supplierSearchText = string.Empty;

    [ObservableProperty]
    private string _articleSearchText = string.Empty;

    [ObservableProperty]
    private string _selectedTierSort = "Nom (A–Z)";

    [ObservableProperty]
    private string _selectedBillingStatusFilter = "all";

    [ObservableProperty]
    private string _billingSearchText = string.Empty;

    [ObservableProperty]
    private bool _includeLegalMentions = true;

    [ObservableProperty]
    private string _dialogKind = string.Empty;

    public BusinessPageViewModel(BusinessPage page, Action<BusinessPage> navigateToPage)
        : base(GetTitle(page), GetDescription(page))
    {
        Page = page;
        _navigateToPage = navigateToPage;
    }

    public BusinessPage Page { get; }

    public TierListRow[] ClientRows { get; } = Array.Empty<TierListRow>();

    public TierListRow[] SupplierRows { get; } = Array.Empty<TierListRow>();

    public IReadOnlyList<string> TierSortOptions { get; } =
    [
        "Nom (A–Z)",
        "Solde décroissant",
        "Solde croissant"
    ];

    public int ClientCount => ClientRows.Length;

    public string ClientCountSummary => $"Clients ({ClientCount})";

    public int ActiveClientCount => ClientRows.Count(row => row.Status == "Actif");

    public string ActiveClientCountSummary => $"Actifs ({ActiveClientCount})";

    public string ClientBalanceTotal => "—";

    public string ClientBalanceSummary => $"Total restant dû ({ClientBalanceTotal})";

    public bool HasClientRows => ClientRows.Length > 0;

    public bool IsClientEmpty => !HasClientRows;

    public int SupplierCount => SupplierRows.Length;

    public string SupplierCountSummary => $"Fournisseurs ({SupplierCount})";

    public int ActiveSupplierCount => SupplierRows.Count(row => row.Status == "Actif");

    public string ActiveSupplierCountSummary => $"Actifs ({ActiveSupplierCount})";

    public string SupplierBalanceTotal => "—";

    public string SupplierBalanceSummary => $"Total à payer ({SupplierBalanceTotal})";

    public bool HasSupplierRows => SupplierRows.Length > 0;

    public bool IsSupplierEmpty => !HasSupplierRows;

    public int ArticleCount => 0;

    public string ArticleCountSummary => $"Références ({ArticleCount})";

    public int SellableArticleCount => 0;

    public string SellableArticleCountSummary => $"Vendables ({SellableArticleCount})";

    public int PurchasableArticleCount => 0;

    public string PurchasableArticleCountSummary => $"Achetables ({PurchasableArticleCount})";

    public bool IsTierSelected => SelectedTier is not null;

    public bool IsClientsPage => Page == BusinessPage.Clients;

    public bool IsSuppliersPage => Page == BusinessPage.Suppliers;

    public bool IsTierDetailsPage => Page == BusinessPage.TierDetails;

    public bool IsArticlesPage => Page == BusinessPage.Articles;

    public bool IsArticleListTab => SelectedArticleTab == "articles";

    public bool IsCategoriesTab => SelectedArticleTab == "categories";

    public bool IsUnitsTab => SelectedArticleTab == "units";

    public bool IsInvoiceEditorPage => Page == BusinessPage.InvoiceEditor;

    public bool IsInvoiceDetailsPage => Page == BusinessPage.InvoiceDetails;

    public bool IsCreditNotesPage => Page == BusinessPage.CreditNotes;

    public bool IsAdvanceInvoicesPage => Page == BusinessPage.AdvanceInvoices;

    public bool IsQuotesPage => Page == BusinessPage.Quotes;

    public bool IsQuoteEditorPage => Page == BusinessPage.QuoteEditor;

    public bool IsRecurringContractsPage => Page == BusinessPage.RecurringContracts;

    public string FirstBillingKpi => Page switch
    {
        BusinessPage.CreditNotes => "Avoirs (0)",
        BusinessPage.AdvanceInvoices => "Acomptes (0)",
        BusinessPage.Quotes => "Devis (0)",
        BusinessPage.RecurringContracts => "Contrats (0)",
        _ => string.Empty
    };

    public string SecondBillingKpi => Page switch
    {
        BusinessPage.CreditNotes => "Factures d’origine (0)",
        BusinessPage.AdvanceInvoices or BusinessPage.Quotes => "Clients concernés (0)",
        BusinessPage.RecurringContracts => "Actifs (0)",
        _ => string.Empty
    };

    public string ThirdBillingKpi => Page switch
    {
        BusinessPage.CreditNotes => "Montant des avoirs (—)",
        BusinessPage.AdvanceInvoices => "Montant facturé (—)",
        BusinessPage.Quotes => "Montant des devis (—)",
        BusinessPage.RecurringContracts => "Prochaine émission (—)",
        _ => string.Empty
    };

    public bool IsGeneralTab => SelectedTab == "general";

    public bool IsAddressesTab => SelectedTab == "addresses";

    public bool IsContactsTab => SelectedTab == "contacts";

    public bool IsBankDetailsTab => SelectedTab == "bank";

    public bool IsHistoryTab => SelectedTab == "history";

    public bool IsAllStatusFilter => SelectedStatusFilter == "all";

    public bool IsActiveStatusFilter => SelectedStatusFilter == "active";

    public bool IsBlockedStatusFilter => SelectedStatusFilter == "blocked";

    public bool IsAllArticleType => SelectedArticleType == "all";

    public bool IsSellableArticleType => SelectedArticleType == "sellable";

    public bool IsPurchasableArticleType => SelectedArticleType == "purchasable";

    public bool IsDialogOpen => !string.IsNullOrEmpty(DialogKind);

    public double DialogMaxWidth => IsPreviewDialog ? 480 : 680;

    public double DialogMaxHeight => IsPreviewDialog ? 500 : 620;

    public bool IsAllBillingStatusFilter => SelectedBillingStatusFilter == "all";

    public bool IsDraftBillingFilter => SelectedBillingStatusFilter == "draft";

    public bool IsValidatedBillingFilter => SelectedBillingStatusFilter == "validated";

    public bool IsCancelledBillingFilter => SelectedBillingStatusFilter == "cancelled";

    public bool IsActiveContractFilter => SelectedBillingStatusFilter == "active";

    public bool IsSuspendedContractFilter => SelectedBillingStatusFilter == "suspended";

    public bool IsEndedContractFilter => SelectedBillingStatusFilter == "ended";

    public bool IsTierDialog => DialogKind == "tier";

    public bool IsQuickTierDialog => DialogKind == "quick-tier";

    public bool IsAddressDialog => DialogKind == "address";

    public bool IsContactDialog => DialogKind == "contact";

    public bool IsBankDialog => DialogKind == "bank";

    public bool IsArticleDialog => DialogKind == "article";

    public bool IsCategoryDialog => DialogKind == "category";

    public bool IsUnitDialog => DialogKind == "unit";

    public bool IsPreviewDialog => DialogKind == "preview";

    public bool IsNotPreviewDialog => !IsPreviewDialog;

    public bool IsCreditDialog => DialogKind == "credit";

    public bool IsAdvanceDialog => DialogKind == "advance";

    public bool IsAdvanceInvoiceDialog => DialogKind == "advance-invoice";

    public bool IsContractDialog => DialogKind == "contract";

    public bool IsQuickPaymentDialog => DialogKind == "quick-payment";

    public string DialogTitle => DialogKind switch
    {
        "tier" => "Créer / modifier un tiers",
        "quick-tier" => "Création rapide d’un tiers",
        "address" => "Ajouter / modifier une adresse",
        "contact" => "Ajouter / modifier un contact",
        "bank" => "Ajouter / modifier des coordonnées bancaires",
        "article" => "Créer / modifier un article ou service",
        "category" => "Gestion des catégories",
        "unit" => "Gestion des unités de mesure",
        "preview" => "Générer la facture en PDF",
        "credit" => "Créer un avoir",
        "advance" => "Déduire un acompte",
        "advance-invoice" => "Créer une facture d’acompte",
        "contract" => "Créer un contrat récurrent",
        "quick-payment" => "Enregistrer un paiement rapide",
        _ => string.Empty
    };

    [RelayCommand]
    private void ShowGeneralTab() => SelectedTab = "general";

    [RelayCommand]
    private void ShowAddressesTab() => SelectedTab = "addresses";

    [RelayCommand]
    private void ShowContactsTab() => SelectedTab = "contacts";

    [RelayCommand]
    private void ShowBankDetailsTab() => SelectedTab = "bank";

    [RelayCommand]
    private void ShowHistoryTab() => SelectedTab = "history";

    [RelayCommand]
    private void ShowAllStatusFilter() => SelectedStatusFilter = "all";

    [RelayCommand]
    private void ShowActiveStatusFilter() => SelectedStatusFilter = "active";

    [RelayCommand]
    private void ShowBlockedStatusFilter() => SelectedStatusFilter = "blocked";

    [RelayCommand]
    private void ShowAllBillingStatusFilter() => SelectedBillingStatusFilter = "all";

    [RelayCommand]
    private void ShowDraftBillingFilter() => SelectedBillingStatusFilter = "draft";

    [RelayCommand]
    private void ShowValidatedBillingFilter() => SelectedBillingStatusFilter = "validated";

    [RelayCommand]
    private void ShowCancelledBillingFilter() => SelectedBillingStatusFilter = "cancelled";

    [RelayCommand]
    private void ShowActiveContractFilter() => SelectedBillingStatusFilter = "active";

    [RelayCommand]
    private void ShowSuspendedContractFilter() => SelectedBillingStatusFilter = "suspended";

    [RelayCommand]
    private void ShowEndedContractFilter() => SelectedBillingStatusFilter = "ended";

    [RelayCommand]
    private void ShowAllArticleType() => SelectedArticleType = "all";

    [RelayCommand]
    private void ShowSellableArticleType() => SelectedArticleType = "sellable";

    [RelayCommand]
    private void ShowPurchasableArticleType() => SelectedArticleType = "purchasable";

    [RelayCommand]
    private void ShowArticleListTab() => SelectedArticleTab = "articles";

    [RelayCommand]
    private void ShowCategoriesTab() => SelectedArticleTab = "categories";

    [RelayCommand]
    private void ShowUnitsTab() => SelectedArticleTab = "units";

    [RelayCommand]
    private void ShowTierDialog() => DialogKind = "tier";

    [RelayCommand]
    private void ShowQuickTierDialog() => DialogKind = "quick-tier";

    [RelayCommand]
    private void ShowAddressDialog() => DialogKind = "address";

    [RelayCommand]
    private void ShowContactDialog() => DialogKind = "contact";

    [RelayCommand]
    private void ShowBankDialog() => DialogKind = "bank";

    [RelayCommand]
    private void ShowArticleDialog() => DialogKind = "article";

    [RelayCommand]
    private void ShowCategoryDialog() => DialogKind = "category";

    [RelayCommand]
    private void ShowUnitDialog() => DialogKind = "unit";

    [RelayCommand]
    private void ShowPreviewDialog() => DialogKind = "preview";

    [RelayCommand]
    private void ShowCreditDialog() => DialogKind = "credit";

    [RelayCommand]
    private void ShowAdvanceDialog() => DialogKind = "advance";

    [RelayCommand]
    private void ShowAdvanceInvoiceDialog() => DialogKind = "advance-invoice";

    [RelayCommand]
    private void ShowContractDialog() => DialogKind = "contract";

    [RelayCommand]
    private void ShowQuoteEditor() => _navigateToPage(BusinessPage.QuoteEditor);

    [RelayCommand]
    private void ShowQuickPaymentDialog() => DialogKind = "quick-payment";

    [RelayCommand]
    private void CloseDialog() => DialogKind = string.Empty;

    partial void OnSelectedTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsGeneralTab));
        OnPropertyChanged(nameof(IsAddressesTab));
        OnPropertyChanged(nameof(IsContactsTab));
        OnPropertyChanged(nameof(IsBankDetailsTab));
        OnPropertyChanged(nameof(IsHistoryTab));
    }

    partial void OnSelectedStatusFilterChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllStatusFilter));
        OnPropertyChanged(nameof(IsActiveStatusFilter));
        OnPropertyChanged(nameof(IsBlockedStatusFilter));
    }

    partial void OnSelectedBillingStatusFilterChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllBillingStatusFilter));
        OnPropertyChanged(nameof(IsDraftBillingFilter));
        OnPropertyChanged(nameof(IsValidatedBillingFilter));
        OnPropertyChanged(nameof(IsCancelledBillingFilter));
        OnPropertyChanged(nameof(IsActiveContractFilter));
        OnPropertyChanged(nameof(IsSuspendedContractFilter));
        OnPropertyChanged(nameof(IsEndedContractFilter));
    }

    partial void OnSelectedArticleTypeChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllArticleType));
        OnPropertyChanged(nameof(IsSellableArticleType));
        OnPropertyChanged(nameof(IsPurchasableArticleType));
    }

    partial void OnSelectedArticleTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsArticleListTab));
        OnPropertyChanged(nameof(IsCategoriesTab));
        OnPropertyChanged(nameof(IsUnitsTab));
    }

    partial void OnSelectedTierChanged(TierListRow? value) =>
        OnPropertyChanged(nameof(IsTierSelected));

    partial void OnDialogKindChanged(string value)
    {
        OnPropertyChanged(nameof(IsDialogOpen));
        OnPropertyChanged(nameof(IsTierDialog));
        OnPropertyChanged(nameof(IsQuickTierDialog));
        OnPropertyChanged(nameof(IsAddressDialog));
        OnPropertyChanged(nameof(IsContactDialog));
        OnPropertyChanged(nameof(IsBankDialog));
        OnPropertyChanged(nameof(IsArticleDialog));
        OnPropertyChanged(nameof(IsCategoryDialog));
        OnPropertyChanged(nameof(IsUnitDialog));
        OnPropertyChanged(nameof(IsPreviewDialog));
        OnPropertyChanged(nameof(IsNotPreviewDialog));
        OnPropertyChanged(nameof(IsCreditDialog));
        OnPropertyChanged(nameof(IsAdvanceDialog));
        OnPropertyChanged(nameof(IsAdvanceInvoiceDialog));
        OnPropertyChanged(nameof(IsContractDialog));
        OnPropertyChanged(nameof(IsQuickPaymentDialog));
        OnPropertyChanged(nameof(DialogTitle));
        OnPropertyChanged(nameof(DialogMaxWidth));
        OnPropertyChanged(nameof(DialogMaxHeight));
    }

    private static string GetTitle(BusinessPage page) => page switch
    {
        BusinessPage.Clients => "Clients",
        BusinessPage.Suppliers => "Fournisseurs",
        BusinessPage.TierDetails => "Fiche tiers",
        BusinessPage.Articles => "Catalogue articles & services",
        BusinessPage.InvoiceEditor => "Éditeur de facture",
        BusinessPage.InvoiceDetails => "Détail d’une facture",
        BusinessPage.CreditNotes => "Avoirs",
        BusinessPage.AdvanceInvoices => "Factures d’acompte",
        BusinessPage.Quotes => "Devis",
        BusinessPage.QuoteEditor => "Éditeur de devis",
        BusinessPage.RecurringContracts => "Contrats récurrents",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    private static string GetDescription(BusinessPage page) => page switch
    {
        BusinessPage.Clients or BusinessPage.Suppliers => "Suivi des comptes et des soldes.",
        BusinessPage.TierDetails => "Informations, coordonnées et historique d’un client ou fournisseur",
        BusinessPage.Articles => "Catalogue des articles et services de la structure",
        BusinessPage.InvoiceEditor => "Saisie des informations et des lignes d’une facture",
        BusinessPage.InvoiceDetails => "Synthèse, règlements, avoirs, acomptes et écriture comptable",
        BusinessPage.CreditNotes or BusinessPage.AdvanceInvoices or BusinessPage.Quotes or BusinessPage.RecurringContracts => string.Empty,
        BusinessPage.QuoteEditor => "Saisie des informations et des lignes d’un devis",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };
}
