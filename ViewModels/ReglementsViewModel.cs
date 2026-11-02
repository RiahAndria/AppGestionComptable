using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class ReglementsViewModel : ViewModelBase
{
    public ReglementsViewModel() : base("Règlements", "Suivi des paiements reçus")
    {
    }

    public ObservableCollection<Payment> Payments { get; } =
    [
        new("REG-2026-021", "02/11/2026", "Atelier Martin", "FAC-2026-014", "Virement", "2 400,00 AR"),
        new("REG-2026-020", "30/10/2026", "Maison Bernard", "FAC-2026-011", "Carte bancaire", "3 200,00 AR"),
        new("REG-2026-019", "28/10/2026", "Café des Arts", "FAC-2026-009", "Chèque", "580,00 AR")
    ];
}
