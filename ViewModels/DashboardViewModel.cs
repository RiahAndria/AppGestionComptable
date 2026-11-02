using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class DashboardViewModel : ViewModelBase
{
    public DashboardViewModel() : base("Tableau de bord", "Vue d'ensemble de l'activité financière")
    {
    }

    public string MonthlyRevenue => "45 850,00 AR";

    public string YearlyRevenue => "468 200,00 AR";

    public string OutstandingAmount => "2 810,00 AR";

    public string CashBalance => "62 430,50 AR";

    public ObservableCollection<Invoice> RecentInvoices { get; } =
    [
        new("FAC-2026-014", "02/11/2026", "Atelier Martin", "2 400,00 AR", "Payée"),
        new("FAC-2026-013", "29/10/2026", "Dupont Conseil", "1 850,00 AR", "En attente"),
        new("FAC-2026-012", "25/10/2026", "Studio Lenoir", "960,00 AR", "Annulée")
    ];
}
