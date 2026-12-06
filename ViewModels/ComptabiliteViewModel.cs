using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class ComptabiliteViewModel : ViewModelBase
{
    public ComptabiliteViewModel() : base("Comptabilité", "Plan comptable, journal d'écriture et grand livre")
    {
    }

    public ObservableCollection<AccountingAccount> Accounts { get; } = [];

    public ObservableCollection<AccountingEntry> Entries { get; } = [];

    public ObservableCollection<LedgerMovement> LedgerEntries { get; } = [];
}
