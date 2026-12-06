using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public enum AdminPage
{
    Structure,
    UsersRoles,
    Audit,
    FiscalPeriods,
    Numbering,
    TaxesPayments
}

public partial class AdminPageViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _selectedTab = "users";

    [ObservableProperty]
    private string _dialogKind = string.Empty;

    public AdminPageViewModel(AdminPage page)
        : base(GetTitle(page), GetDescription(page))
    {
        Page = page;
    }

    public AdminPage Page { get; }

    public bool IsStructurePage => Page == AdminPage.Structure;

    public bool IsUsersRolesPage => Page == AdminPage.UsersRoles;

    public bool IsAuditPage => Page == AdminPage.Audit;

    public bool IsFiscalPeriodsPage => Page == AdminPage.FiscalPeriods;

    public bool IsNumberingPage => Page == AdminPage.Numbering;

    public bool IsTaxesPaymentsPage => Page == AdminPage.TaxesPayments;

    public bool IsUsersTab => SelectedTab == "users";

    public bool IsRolesTab => SelectedTab == "roles";

    public bool IsTaxesTab => SelectedTab == "taxes";

    public bool IsPaymentsTab => SelectedTab == "payments";

    public bool IsDialogOpen => !string.IsNullOrEmpty(DialogKind);

    public bool IsUserDialog => DialogKind == "user";

    public bool IsAssignRolesDialog => DialogKind == "assign-roles";

    public bool IsRoleDialog => DialogKind == "role";

    public string DialogTitle => DialogKind switch
    {
        "user" => "Créer / modifier un utilisateur",
        "assign-roles" => "Attribuer des rôles",
        "role" => "Créer / éditer un rôle",
        _ => string.Empty
    };

    [RelayCommand]
    private void ShowUsersTab() => SelectedTab = "users";

    [RelayCommand]
    private void ShowRolesTab() => SelectedTab = "roles";

    [RelayCommand]
    private void ShowTaxesTab() => SelectedTab = "taxes";

    [RelayCommand]
    private void ShowPaymentsTab() => SelectedTab = "payments";

    [RelayCommand]
    private void ShowUserDialog() => DialogKind = "user";

    [RelayCommand]
    private void ShowAssignRolesDialog() => DialogKind = "assign-roles";

    [RelayCommand]
    private void ShowRoleDialog() => DialogKind = "role";

    [RelayCommand]
    private void CloseDialog() => DialogKind = string.Empty;

    partial void OnSelectedTabChanged(string value)
    {
        OnPropertyChanged(nameof(IsUsersTab));
        OnPropertyChanged(nameof(IsRolesTab));
        OnPropertyChanged(nameof(IsTaxesTab));
        OnPropertyChanged(nameof(IsPaymentsTab));
    }

    partial void OnDialogKindChanged(string value)
    {
        OnPropertyChanged(nameof(IsDialogOpen));
        OnPropertyChanged(nameof(IsUserDialog));
        OnPropertyChanged(nameof(IsAssignRolesDialog));
        OnPropertyChanged(nameof(IsRoleDialog));
        OnPropertyChanged(nameof(DialogTitle));
    }

    private static string GetTitle(AdminPage page) => page switch
    {
        AdminPage.Structure => "Paramètres de la structure",
        AdminPage.UsersRoles => "Utilisateurs & rôles",
        AdminPage.Audit => "Journal d’audit",
        AdminPage.FiscalPeriods => "Exercices & périodes comptables",
        AdminPage.Numbering => "Séquences de numérotation",
        AdminPage.TaxesPayments => "Paramètres fiscaux & paiements",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    private static string GetDescription(AdminPage page) => page switch
    {
        AdminPage.Structure => "Informations légales, devise principale et mentions des factures",
        AdminPage.UsersRoles => "Gestion des comptes, des rôles et des permissions",
        AdminPage.Audit => "Historique des actions enregistrées dans l’application",
        AdminPage.FiscalPeriods => "Paramétrage des exercices et de leurs périodes",
        AdminPage.Numbering => "Format et progression des numéros de documents",
        AdminPage.TaxesPayments => "Configuration des taxes et des modes de paiement",
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };
}
