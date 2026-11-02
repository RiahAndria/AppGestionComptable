using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class FacturationViewModel : ViewModelBase
{
    public FacturationViewModel() : base("Facturation", "Création et suivi des factures clients")
    {
    }

    public ObservableCollection<Invoice> Invoices { get; } =
    [
        new("FAC-2026-014", "02/11/2026", "Atelier Martin", "2 400,00 AR", "Payée"),
        new("FAC-2026-013", "29/10/2026", "Dupont Conseil", "1 850,00 AR", "En attente"),
        new("FAC-2026-012", "25/10/2026", "Studio Lenoir", "960,00 AR", "Annulée")
    ];
}
