using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Stage.Models;

namespace Stage.ViewModels;

public sealed partial class FacturationViewModel : ViewModelBase
{
    private readonly Action _openInvoiceEditor;

    public FacturationViewModel(Action openInvoiceEditor)
        : base("Facturation", "Liste et suivi des factures clients")
    {
        _openInvoiceEditor = openInvoiceEditor;
    }

    public ObservableCollection<Invoice> Invoices { get; } = [];

    [RelayCommand]
    private void OpenInvoiceEditor() => _openInvoiceEditor();
}
