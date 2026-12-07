using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public enum FinancePage
{
    TreasuryAccounts,
    Payments,
    PaymentEntry,
    PaymentDetails,
    PaymentIncidents,
    AccountPlan,
    Journals,
    AccountingEntries,
    EntryEditor,
    EntryDetails,
    Lettrage,
    Statements
}

public sealed record TreasuryAccountRow(
    string Code,
    string Label,
    string Type,
    string Organization,
    string Balance,
    string Journal,
    string AccountingAccount,
    string Status);

public partial class FinancePageViewModel : ViewModelBase
{
    [ObservableProperty]
    private TreasuryAccountRow? _selectedTreasuryAccount;

    [ObservableProperty]
    private string _selectedDirection = "all";

    [ObservableProperty]
    private string _selectedPaymentStatus = "all";

    [ObservableProperty]
    private string _selectedStatementTab = "journal";

    [ObservableProperty]
    private string _dialogKind = string.Empty;

    [ObservableProperty]
    private string _paymentAmount = string.Empty;

    private readonly Action<FinancePage> _navigateToFinancePage;
    private readonly Action<BusinessPage> _navigateToBusinessPage;
    private readonly bool _canReverseAccountingEntries;

    public FinancePageViewModel(
        FinancePage page,
        Action<FinancePage> navigateToFinancePage,
        Action<BusinessPage> navigateToBusinessPage,
        bool canReverseAccountingEntries = false)
        : base(GetTitle(page), GetDescription(page))
    {
        Page = page;
        _navigateToFinancePage = navigateToFinancePage;
        _navigateToBusinessPage = navigateToBusinessPage;
        _canReverseAccountingEntries = canReverseAccountingEntries;
        PaymentAllocations.CollectionChanged += OnPaymentAllocationsChanged;
        EntryLines.CollectionChanged += OnEntryLinesChanged;
        LettrageLines.CollectionChanged += OnLettrageLinesChanged;
    }

    public FinancePage Page { get; }

    public TreasuryAccountRow[] TreasuryAccounts { get; } =
    [
        new("exemple", "exemple", "exemple", "exemple", "exemple", "exemple", "exemple", "exemple")
    ];

    public bool IsTreasuryAccountSelected => SelectedTreasuryAccount is not null;

    public ObservableCollection<PaymentAllocationLineViewModel> PaymentAllocations { get; } = [];

    public ObservableCollection<ManualEntryLineViewModel> EntryLines { get; } = [];

    public ObservableCollection<LettrageLineViewModel> LettrageLines { get; } = [];

    public bool IsTreasuryAccountsPage => Page == FinancePage.TreasuryAccounts;

    public bool IsPaymentsPage => Page == FinancePage.Payments;

    public bool IsPaymentEntryPage => Page == FinancePage.PaymentEntry;

    public bool IsPaymentDetailsPage => Page == FinancePage.PaymentDetails;

    public bool IsPaymentIncidentsPage => Page == FinancePage.PaymentIncidents;

    public bool IsAccountPlanPage => Page == FinancePage.AccountPlan;

    public bool IsJournalsPage => Page == FinancePage.Journals;

    public bool IsAccountingEntriesPage => Page == FinancePage.AccountingEntries;

    public bool IsEntryEditorPage => Page == FinancePage.EntryEditor;

    public bool IsEntryDetailsPage => Page == FinancePage.EntryDetails;

    public bool IsLettragePage => Page == FinancePage.Lettrage;

    public bool IsStatementsPage => Page == FinancePage.Statements;

    public bool CanReverseEntry => _canReverseAccountingEntries;

    public bool IsAllDirections => SelectedDirection == "all";

    public bool IsIncomingSelected => SelectedDirection == "incoming";

    public bool IsOutgoingSelected => SelectedDirection == "outgoing";

    public bool IsAllPaymentStatuses => SelectedPaymentStatus == "all";

    public bool IsProvisionalSelected => SelectedPaymentStatus == "provisional";

    public bool IsValidatedSelected => SelectedPaymentStatus == "validated";

    public bool IsIncidentSelected => SelectedPaymentStatus == "incident";

    public bool IsJournalTab => SelectedStatementTab == "journal";

    public bool IsLedgerTab => SelectedStatementTab == "ledger";

    public bool IsTrialBalanceTab => SelectedStatementTab == "trial-balance";

    public bool IsDialogOpen => !string.IsNullOrEmpty(DialogKind);

    public bool IsTreasuryAccountDialog => DialogKind == "treasury-account";

    public bool IsPaymentIncidentDialog => DialogKind == "payment-incident";

    public bool IsCancelLettrageDialog => DialogKind == "cancel-lettrage";

    public bool IsAccountDialog => DialogKind == "account";

    public bool IsJournalDialog => DialogKind == "journal";

    public bool IsReverseEntryDialog => DialogKind == "reverse-entry";

    public bool IsOfficialEditionDialog => DialogKind == "official-edition";

    public bool IsPaymentAllocationsEmpty => PaymentAllocations.Count == 0;

    public bool IsEntryLinesEmpty => EntryLines.Count == 0;

    public bool IsLettrageLinesEmpty => LettrageLines.Count == 0;

    public string DialogTitle => DialogKind switch
    {
        "treasury-account" => "Créer / modifier un compte de trésorerie",
        "payment-incident" => "Signaler un incident de paiement",
        "cancel-lettrage" => "Annuler un lettrage",
        "account" => "Créer / modifier un compte comptable",
        "journal" => "Créer / modifier un journal",
        "reverse-entry" => "Contre-passer / extourner l’écriture",
        "official-edition" => "Générer une édition officielle",
        _ => string.Empty
    };

    public decimal TotalAllocated
    {
        get
        {
            decimal total = 0;
            foreach (var allocation in PaymentAllocations)
            {
                if (allocation.IsSelected)
                    total += ParseAmount(allocation.AmountToAllocate);
            }

            return total;
        }
    }

    public decimal AllocationDifference => ParseAmount(PaymentAmount) - TotalAllocated;

    public string TotalAllocatedText => FormatAmount(TotalAllocated);

    public string AllocationDifferenceText => FormatAmount(AllocationDifference);

    public string AllocationStatus
    {
        get
        {
            if (string.IsNullOrWhiteSpace(PaymentAmount))
                return "Saisissez le montant du règlement pour visualiser la répartition.";
            if (PaymentAllocations.Count == 0)
                return "Aucune facture non soldée disponible pour l’imputation.";
            if (AllocationDifference > 0)
                return $"Trop-perçu à traiter : {FormatAmount(AllocationDifference)}";
            if (AllocationDifference < 0)
                return $"Montant imputé supérieur au règlement de {FormatAmount(-AllocationDifference)}";
            return "Le montant du règlement est entièrement imputé.";
        }
    }

    public decimal TotalDebit
    {
        get
        {
            decimal total = 0;
            foreach (var line in EntryLines)
                total += ParseAmount(line.Debit);
            return total;
        }
    }

    public decimal TotalCredit
    {
        get
        {
            decimal total = 0;
            foreach (var line in EntryLines)
                total += ParseAmount(line.Credit);
            return total;
        }
    }

    public decimal EntryDifference => TotalDebit - TotalCredit;

    public string TotalDebitText => FormatAmount(TotalDebit);

    public string TotalCreditText => FormatAmount(TotalCredit);

    public string EntryDifferenceText => FormatAmount(EntryDifference);

    public bool CanValidateEntry =>
        EntryLines.Count > 0 && TotalDebit + TotalCredit > 0 && EntryDifference == 0;

    public string EntryValidationMessage => EntryLines.Count == 0
        ? "Ajoutez au moins une ligne avant de valider."
        : TotalDebit + TotalCredit == 0
            ? "Saisissez un montant au débit ou au crédit."
        : CanValidateEntry
            ? "L’écriture est équilibrée."
            : "Le total débit et le total crédit doivent être égaux.";

    public decimal SelectedLettrageBalance
    {
        get
        {
            decimal total = 0;
            foreach (var line in LettrageLines)
            {
                if (line.IsSelected)
                    total += ParseAmount(line.Debit) - ParseAmount(line.Credit);
            }

            return total;
        }
    }

    public string SelectedLettrageBalanceText => FormatAmount(SelectedLettrageBalance);

    public string LettrageStatus
    {
        get
        {
            foreach (var line in LettrageLines)
            {
                if (line.IsSelected)
                    return SelectedLettrageBalance == 0
                        ? "Le solde sélectionné est nul : le lettrage peut être validé."
                        : "Le solde sélectionné doit être égal à zéro.";
            }

            return "Sélectionnez des lignes non lettrées.";
        }
    }

    public bool CanValidateLettrage
    {
        get
        {
            foreach (var line in LettrageLines)
            {
                if (line.IsSelected)
                    return SelectedLettrageBalance == 0;
            }

            return false;
        }
    }

    [RelayCommand]
    private void ShowAllDirections() => SelectedDirection = "all";

    [RelayCommand]
    private void ShowIncoming() => SelectedDirection = "incoming";

    [RelayCommand]
    private void ShowOutgoing() => SelectedDirection = "outgoing";

    [RelayCommand]
    private void ShowAllPaymentStatuses() => SelectedPaymentStatus = "all";

    [RelayCommand]
    private void ShowProvisional() => SelectedPaymentStatus = "provisional";

    [RelayCommand]
    private void ShowValidated() => SelectedPaymentStatus = "validated";

    [RelayCommand]
    private void ShowIncidents() => SelectedPaymentStatus = "incident";

    [RelayCommand]
    private void ShowJournalTab() => SelectedStatementTab = "journal";

    [RelayCommand]
    private void ShowLedgerTab() => SelectedStatementTab = "ledger";

    [RelayCommand]
    private void ShowTrialBalanceTab() => SelectedStatementTab = "trial-balance";

    [RelayCommand]
    private void AddEntryLine() => EntryLines.Add(new ManualEntryLineViewModel());

    [RelayCommand]
    private void NavigateToPaymentEntry() => _navigateToFinancePage(FinancePage.PaymentEntry);

    [RelayCommand]
    private void NavigateToPaymentDetails() => _navigateToFinancePage(FinancePage.PaymentDetails);

    [RelayCommand]
    private void NavigateToEntryEditor() => _navigateToFinancePage(FinancePage.EntryEditor);

    [RelayCommand]
    private void NavigateToEntryDetails() => _navigateToFinancePage(FinancePage.EntryDetails);

    [RelayCommand]
    private void NavigateToPaymentIncidents() => _navigateToFinancePage(FinancePage.PaymentIncidents);

    [RelayCommand]
    private void NavigateToInvoiceDetails() => _navigateToBusinessPage(BusinessPage.InvoiceDetails);

    [RelayCommand]
    private void ShowCancelLettrageDialog() => DialogKind = "cancel-lettrage";

    [RelayCommand]
    private void ShowTreasuryAccountDialog() => DialogKind = "treasury-account";

    [RelayCommand]
    private void ShowPaymentIncidentDialog() => DialogKind = "payment-incident";

    [RelayCommand]
    private void ShowAccountDialog() => DialogKind = "account";

    [RelayCommand]
    private void ShowJournalDialog() => DialogKind = "journal";

    [RelayCommand]
    private void ShowReverseEntryDialog()
    {
        if (CanReverseEntry)
        {
            DialogKind = "reverse-entry";
        }
    }

    [RelayCommand]
    private void ShowOfficialEditionDialog() => DialogKind = "official-edition";

    [RelayCommand]
    private void CloseDialog() => DialogKind = string.Empty;

    partial void OnSelectedDirectionChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllDirections));
        OnPropertyChanged(nameof(IsIncomingSelected));
        OnPropertyChanged(nameof(IsOutgoingSelected));
    }

    partial void OnSelectedPaymentStatusChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllPaymentStatuses));
        OnPropertyChanged(nameof(IsProvisionalSelected));
        OnPropertyChanged(nameof(IsValidatedSelected));
        OnPropertyChanged(nameof(IsIncidentSelected));
    }

    partial void OnSelectedStatementTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsJournalTab));
        OnPropertyChanged(nameof(IsLedgerTab));
        OnPropertyChanged(nameof(IsTrialBalanceTab));
    }

    partial void OnSelectedTreasuryAccountChanged(TreasuryAccountRow? value) =>
        OnPropertyChanged(nameof(IsTreasuryAccountSelected));

    partial void OnPaymentAmountChanged(string value) => NotifyAllocationChanged();

    partial void OnDialogKindChanged(string value)
    {
        OnPropertyChanged(nameof(IsDialogOpen));
        OnPropertyChanged(nameof(IsTreasuryAccountDialog));
        OnPropertyChanged(nameof(IsPaymentIncidentDialog));
        OnPropertyChanged(nameof(IsCancelLettrageDialog));
        OnPropertyChanged(nameof(IsAccountDialog));
        OnPropertyChanged(nameof(IsJournalDialog));
        OnPropertyChanged(nameof(IsReverseEntryDialog));
        OnPropertyChanged(nameof(IsOfficialEditionDialog));
        OnPropertyChanged(nameof(DialogTitle));
    }

    private void OnPaymentAllocationsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        DetachLines<PaymentAllocationLineViewModel>(e.OldItems, line => line.PropertyChanged -= OnPaymentAllocationChanged);
        AttachLines<PaymentAllocationLineViewModel>(e.NewItems, line => line.PropertyChanged += OnPaymentAllocationChanged);
        OnPropertyChanged(nameof(IsPaymentAllocationsEmpty));
        NotifyAllocationChanged();
    }

    private void OnPaymentAllocationChanged(object? sender, PropertyChangedEventArgs e) =>
        NotifyAllocationChanged();

    private void NotifyAllocationChanged()
    {
        OnPropertyChanged(nameof(TotalAllocated));
        OnPropertyChanged(nameof(AllocationDifference));
        OnPropertyChanged(nameof(TotalAllocatedText));
        OnPropertyChanged(nameof(AllocationDifferenceText));
        OnPropertyChanged(nameof(AllocationStatus));
    }

    private void OnEntryLinesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        DetachLines<ManualEntryLineViewModel>(e.OldItems, line => line.PropertyChanged -= OnEntryLineChanged);
        AttachLines<ManualEntryLineViewModel>(e.NewItems, line => line.PropertyChanged += OnEntryLineChanged);
        OnPropertyChanged(nameof(IsEntryLinesEmpty));
        NotifyEntryTotalsChanged();
    }

    private void OnEntryLineChanged(object? sender, PropertyChangedEventArgs e) =>
        NotifyEntryTotalsChanged();

    private void NotifyEntryTotalsChanged()
    {
        OnPropertyChanged(nameof(TotalDebit));
        OnPropertyChanged(nameof(TotalCredit));
        OnPropertyChanged(nameof(EntryDifference));
        OnPropertyChanged(nameof(TotalDebitText));
        OnPropertyChanged(nameof(TotalCreditText));
        OnPropertyChanged(nameof(EntryDifferenceText));
        OnPropertyChanged(nameof(CanValidateEntry));
        OnPropertyChanged(nameof(EntryValidationMessage));
    }

    private void OnLettrageLinesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        DetachLines<LettrageLineViewModel>(e.OldItems, line => line.PropertyChanged -= OnLettrageLineChanged);
        AttachLines<LettrageLineViewModel>(e.NewItems, line => line.PropertyChanged += OnLettrageLineChanged);
        OnPropertyChanged(nameof(IsLettrageLinesEmpty));
        NotifyLettrageChanged();
    }

    private void OnLettrageLineChanged(object? sender, PropertyChangedEventArgs e) =>
        NotifyLettrageChanged();

    private void NotifyLettrageChanged()
    {
        OnPropertyChanged(nameof(SelectedLettrageBalance));
        OnPropertyChanged(nameof(SelectedLettrageBalanceText));
        OnPropertyChanged(nameof(LettrageStatus));
        OnPropertyChanged(nameof(CanValidateLettrage));
    }

    private static void AttachLines<T>(System.Collections.IList? items, Action<T> attach)
    {
        if (items is null)
            return;

        foreach (var item in items)
        {
            if (item is T line)
                attach(line);
        }
    }

    private static void DetachLines<T>(System.Collections.IList? items, Action<T> detach)
    {
        if (items is null)
            return;

        foreach (var item in items)
        {
            if (item is T line)
                detach(line);
        }
    }

    private static decimal ParseAmount(string value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.CurrentCulture, out var amount)
            ? amount
            : 0;

    private static string FormatAmount(decimal value) =>
        value.ToString("N2", CultureInfo.CurrentCulture);

    private static string GetTitle(FinancePage page) => page switch
    {
        FinancePage.TreasuryAccounts => "Comptes de trésorerie",
        FinancePage.Payments => "Liste des règlements",
        FinancePage.PaymentEntry => "Saisie d’un règlement",
        FinancePage.PaymentDetails => "Détail d’un règlement",
        FinancePage.PaymentIncidents => "Incidents de paiement",
        FinancePage.AccountPlan => "Plan comptable",
        FinancePage.Journals => "Journaux comptables",
        FinancePage.AccountingEntries => "Écritures comptables",
        FinancePage.EntryEditor => "Saisie d’écriture (OD / manuel)",
        FinancePage.EntryDetails => "Détail d’une écriture",
        FinancePage.Lettrage => "Lettrage des comptes",
        FinancePage.Statements => "États comptables & éditions légales",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    private static string GetDescription(FinancePage page) => page switch
    {
        FinancePage.TreasuryAccounts => "Caisses et comptes bancaires, soldes et rattachements comptables",
        FinancePage.Payments => "Encaissements, décaissements, modes de paiement et statuts",
        FinancePage.PaymentEntry => "Saisie et imputation d’un règlement sur les factures du tiers",
        FinancePage.PaymentDetails => "Récapitulatif, imputations, justificatif et écriture comptable",
        FinancePage.PaymentIncidents => "Suivi des incidents et des écritures de contre-passation",
        FinancePage.AccountPlan => "Comptes comptables organisés par classe",
        FinancePage.Journals => "Journaux de ventes, achats, banque, caisse et opérations diverses",
        FinancePage.AccountingEntries => "Consultation filtrable des écritures comptables",
        FinancePage.EntryEditor => "Saisie multi-lignes avec contrôle de l’équilibre débit / crédit",
        FinancePage.EntryDetails => "Lignes de l’écriture et piste d’audit vers la pièce source",
        FinancePage.Lettrage => "Sélection des mouvements à lettrer et contrôle du solde",
        FinancePage.Statements => "Journal, grand livre, balance générale et éditions officielles",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };
}

public partial class PaymentAllocationLineViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private string _invoiceNumber = string.Empty;

    [ObservableProperty]
    private string _dueDate = string.Empty;

    [ObservableProperty]
    private string _remainingBalance = string.Empty;

    [ObservableProperty]
    private string _amountToAllocate = string.Empty;
}

public partial class ManualEntryLineViewModel : ObservableObject
{
    [ObservableProperty]
    private string _account = string.Empty;

    [ObservableProperty]
    private string _thirdParty = string.Empty;

    [ObservableProperty]
    private string _label = string.Empty;

    [ObservableProperty]
    private string _debit = string.Empty;

    [ObservableProperty]
    private string _credit = string.Empty;
}

public partial class LettrageLineViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isSelected;

    [ObservableProperty]
    private string _reference = string.Empty;

    [ObservableProperty]
    private string _date = string.Empty;

    [ObservableProperty]
    private string _label = string.Empty;

    [ObservableProperty]
    private string _debit = string.Empty;

    [ObservableProperty]
    private string _credit = string.Empty;
}
