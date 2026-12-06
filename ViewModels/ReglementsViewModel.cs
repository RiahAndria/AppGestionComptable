using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class ReglementsViewModel : ViewModelBase
{
    public ReglementsViewModel() : base("Règlements", "Suivi des paiements reçus")
    {
    }

    public ObservableCollection<Payment> Payments { get; } = [];
}
