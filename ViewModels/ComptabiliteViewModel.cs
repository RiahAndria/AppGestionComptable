using System.Collections.ObjectModel;
using Stage.Models;

namespace Stage.ViewModels;

public sealed class ComptabiliteViewModel : ViewModelBase
{
    public ComptabiliteViewModel() : base("Comptabilité", "Plan comptable, journal d'écriture et grand livre")
    {
    }

    public ObservableCollection<AccountingAccount> Accounts { get; } =
    [
        new("411000", "Clients", "Tiers"),
        new("512000", "Banque", "Trésorerie"),
        new("706000", "Prestations de services", "Produits"),
        new("445710", "TVA collectée", "Taxes")
    ];

    public ObservableCollection<AccountingEntry> Entries { get; } =
    [
        new("02/11/2026", "BQ-2026-021", "512000 Banque", "411000 Clients", "Règlement Atelier Martin", "2 400,00 AR"),
        new("29/10/2026", "VE-2026-014", "411000 Clients", "706000 Prestations", "Facture Atelier Martin", "2 000,00 AR"),
        new("29/10/2026", "VE-2026-014", "411000 Clients", "445710 TVA collectée", "TVA facture Atelier Martin", "400,00 AR")
    ];

    public ObservableCollection<LedgerMovement> LedgerEntries { get; } =
    [
        new("29/10/2026", "VE-2026-014", "Facture Atelier Martin", "2 400,00 AR", "—", "2 400,00 AR"),
        new("02/11/2026", "BQ-2026-021", "Règlement Atelier Martin", "—", "2 400,00 AR", "0,00 AR")
    ];
}
