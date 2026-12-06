using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stage.Models;

namespace Stage.ViewModels;

public sealed partial class FacturationViewModel : ViewModelBase
{
    private readonly Action _openInvoiceEditor;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _selectedStatusFilter = "all";

    public FacturationViewModel(Action openInvoiceEditor)
        : base("Facturation", string.Empty)
    {
        _openInvoiceEditor = openInvoiceEditor;
        Invoices.CollectionChanged += (_, _) =>
        {
            RefreshInvoices();
            OnPropertyChanged(nameof(InvoiceCountSummary));
            OnPropertyChanged(nameof(ClientCountSummary));
        };
    }

    public ObservableCollection<Invoice> Invoices { get; } = [];

    public ObservableCollection<Invoice> FilteredInvoices { get; } = [];

    public string InvoiceCountSummary => $"Factures ({Invoices.Count})";

    public string ClientCountSummary =>
        $"Clients concernés ({Invoices.Select(invoice => invoice.Client).Where(client => !string.IsNullOrWhiteSpace(client)).Distinct(StringComparer.OrdinalIgnoreCase).Count()})";

    public string InvoiceAmountSummary => "Montant TTC (—)";

    public bool HasFilteredInvoices => FilteredInvoices.Count > 0;

    public bool IsInvoiceListEmpty => !HasFilteredInvoices;

    public bool IsAllStatusFilter => SelectedStatusFilter == "all";

    public bool IsDraftStatusFilter => SelectedStatusFilter == "draft";

    public bool IsValidatedStatusFilter => SelectedStatusFilter == "validated";

    public bool IsCancelledStatusFilter => SelectedStatusFilter == "cancelled";

    [RelayCommand]
    private void OpenInvoiceEditor() => _openInvoiceEditor();

    [RelayCommand]
    private void ShowAllStatusFilter() => SelectedStatusFilter = "all";

    [RelayCommand]
    private void ShowDraftStatusFilter() => SelectedStatusFilter = "draft";

    [RelayCommand]
    private void ShowValidatedStatusFilter() => SelectedStatusFilter = "validated";

    [RelayCommand]
    private void ShowCancelledStatusFilter() => SelectedStatusFilter = "cancelled";

    partial void OnSearchTextChanged(string value) => RefreshInvoices();

    partial void OnSelectedStatusFilterChanged(string value)
    {
        OnPropertyChanged(nameof(IsAllStatusFilter));
        OnPropertyChanged(nameof(IsDraftStatusFilter));
        OnPropertyChanged(nameof(IsValidatedStatusFilter));
        OnPropertyChanged(nameof(IsCancelledStatusFilter));
        RefreshInvoices();
    }

    private void RefreshInvoices()
    {
        FilteredInvoices.Clear();
        var search = SearchText.Trim();

        foreach (var invoice in Invoices.Where(MatchesSelectedStatus))
        {
            if (search.Length == 0 || MatchesSearch(invoice, search))
            {
                FilteredInvoices.Add(invoice);
            }
        }

        OnPropertyChanged(nameof(HasFilteredInvoices));
        OnPropertyChanged(nameof(IsInvoiceListEmpty));
    }

    private bool MatchesSelectedStatus(Invoice invoice) => SelectedStatusFilter switch
    {
        "draft" => ContainsAny(invoice.Status, "brouillon", "provisoire", "draft"),
        "validated" => ContainsAny(invoice.Status, "valid"),
        "cancelled" => ContainsAny(invoice.Status, "annul", "cancel"),
        _ => true
    };

    private static bool MatchesSearch(Invoice invoice, string search) =>
        invoice.Number.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Date.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.DueDate.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Client.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Subject.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Type.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Amount.Contains(search, StringComparison.OrdinalIgnoreCase) ||
        invoice.Status.Contains(search, StringComparison.OrdinalIgnoreCase);

    private static bool ContainsAny(string value, params string[] fragments) =>
        fragments.Any(fragment => value.Contains(fragment, StringComparison.OrdinalIgnoreCase));
}
