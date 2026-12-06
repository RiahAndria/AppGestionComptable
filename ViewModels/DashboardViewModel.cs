using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public sealed partial class DashboardViewModel : ViewModelBase
{
    public DashboardViewModel(Action openInvoiceDetails, Action openTierDetails)
        : base("Tableau de bord", string.Empty)
    {
        AgedReceivables = [];
        OverdueInvoices = [];
        AgedReceivables.CollectionChanged += OnAgedReceivablesChanged;
        OverdueInvoices.CollectionChanged += OnOverdueInvoicesChanged;
        OpenInvoiceDetails = openInvoiceDetails;
        OpenTierDetails = openTierDetails;
    }

    public string InvoicedRevenue => "—";

    public string CollectedAmount => "—";

    public string CollectionRate => "—";

    public string TreasuryTotal => "—";

    public string OverdueReceivablesTotal => "—";

    public string UpcomingPayablesTotal => "—";

    public IReadOnlyList<string> QuickPeriods { get; } =
    [
        "Mois en cours",
        "Trimestre en cours",
        "Exercice sélectionné"
    ];

    [ObservableProperty]
    private string _selectedQuickPeriod = "Mois en cours";

    public ObservableCollection<AgedReceivableRowViewModel> AgedReceivables { get; }

    public ObservableCollection<OverdueInvoiceRowViewModel> OverdueInvoices { get; }

    public bool HasAgedReceivables => AgedReceivables.Count > 0;

    public bool HasOverdueInvoices => OverdueInvoices.Count > 0;

    public Action OpenInvoiceDetails { get; }

    public Action OpenTierDetails { get; }

    [RelayCommand]
    private void NavigateToInvoiceDetails() => OpenInvoiceDetails();

    [RelayCommand]
    private void NavigateToTierDetails() => OpenTierDetails();

    private void OnAgedReceivablesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        OnPropertyChanged(nameof(HasAgedReceivables));

    private void OnOverdueInvoicesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        OnPropertyChanged(nameof(HasOverdueInvoices));
}

public partial class AgedReceivableRowViewModel : ObservableObject
{
    private readonly Action _openTierDetails;

    [ObservableProperty]
    private string _thirdPartyCode = string.Empty;

    [ObservableProperty]
    private string _thirdPartyName = string.Empty;

    [ObservableProperty]
    private string _days0To30 = string.Empty;

    [ObservableProperty]
    private string _days31To60 = string.Empty;

    [ObservableProperty]
    private string _days61To90 = string.Empty;

    [ObservableProperty]
    private string _daysOver90 = string.Empty;

    [ObservableProperty]
    private string _total = string.Empty;

    public AgedReceivableRowViewModel(Action openTierDetails)
    {
        _openTierDetails = openTierDetails;
    }

    [RelayCommand]
    private void OpenTierDetails() => _openTierDetails();
}

public partial class OverdueInvoiceRowViewModel : ObservableObject
{
    private readonly Action _openInvoiceDetails;
    private readonly Action _openTierDetails;

    [ObservableProperty]
    private string _invoiceNumber = string.Empty;

    [ObservableProperty]
    private string _dueDate = string.Empty;

    [ObservableProperty]
    private string _thirdPartyName = string.Empty;

    [ObservableProperty]
    private string _remainingBalance = string.Empty;

    [ObservableProperty]
    private string _daysOverdue = string.Empty;

    public OverdueInvoiceRowViewModel(Action openInvoiceDetails, Action openTierDetails)
    {
        _openInvoiceDetails = openInvoiceDetails;
        _openTierDetails = openTierDetails;
    }

    [RelayCommand]
    private void OpenInvoiceDetails() => _openInvoiceDetails();

    [RelayCommand]
    private void OpenTierDetails() => _openTierDetails();
}
