using System;
using System.Collections.Generic;
using System.Linq;

namespace Stage.ViewModels;

internal enum PageAccess
{
    Denied,
    ReadOnly,
    Full
}

internal enum AppFeature
{
    Dashboard,
    Structure,
    UsersRoles,
    Audit,
    FiscalPeriods,
    Numbering,
    CurrenciesAndExchangeRates,
    Taxes,
    PaymentMethods,
    ClientsSuppliers,
    Catalogue,
    Invoices,
    CreditNotesAndAdvances,
    QuotesAndRecurringContracts,
    TreasuryAccounts,
    Payments,
    PaymentIncidents,
    AccountPlan,
    Journals,
    AccountingEntries,
    Reconciliation,
    Statements,
    Profile
}

internal static class RoleAccessPolicy
{
    private const string Admin = "ADMIN";
    private const string ChiefAccountant = "CHEF_COMPTABLE";
    private const string Accountant = "COMPTABLE";
    private const string BillingAgent = "AGENT_FACTURATION";
    private const string Treasurer = "TRESORIER";
    private const string Management = "DIRECTION";
    private const string Auditor = "AUDITEUR";

    private static readonly IReadOnlyDictionary<AppFeature, Dictionary<string, PageAccess>> Permissions =
        CreatePermissions();

    public static PageAccess GetAccess(
        IEnumerable<string> roleCodes,
        AppFeature feature,
        IReadOnlyCollection<string>? permissionCodes = null)
    {
        if (feature == AppFeature.Profile)
        {
            return PageAccess.Full;
        }

        if (permissionCodes is { Count: > 0 })
        {
            var featureCode = GetPermissionFeatureCode(feature);
            var prefix = featureCode + "_";
            var matchingPermissions = permissionCodes
                .Where(code => code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (matchingPermissions.Length == 0)
            {
                return PageAccess.Denied;
            }

            if (!matchingPermissions.Contains(prefix + "LECTURE", StringComparer.OrdinalIgnoreCase))
            {
                return PageAccess.Denied;
            }

            var requiredWriteActions = new[]
            {
                prefix + "CREATION",
                prefix + "MODIFICATION",
                prefix + "VALIDATION",
                prefix + "EXPORT"
            };
            if (feature != AppFeature.AccountingEntries)
            {
                requiredWriteActions = [.. requiredWriteActions, prefix + "ANNULATION"];
            }

            return requiredWriteActions.All(action =>
                matchingPermissions.Contains(action, StringComparer.OrdinalIgnoreCase))
                ? PageAccess.Full
                : PageAccess.ReadOnly;
        }

        var result = PageAccess.Denied;
        if (!Permissions.TryGetValue(feature, out var grants))
        {
            return result;
        }

        foreach (var roleCode in roleCodes)
        {
            if (grants.TryGetValue(roleCode, out var access) && access > result)
            {
                result = access;
            }
        }

        return result;
    }

    public static PageAccess GetTaxesPaymentsAccess(
        IEnumerable<string> roleCodes,
        IReadOnlyCollection<string>? permissionCodes = null)
    {
        var taxes = GetAccess(roleCodes, AppFeature.Taxes, permissionCodes);
        var paymentMethods = GetAccess(roleCodes, AppFeature.PaymentMethods, permissionCodes);
        return taxes > paymentMethods ? taxes : paymentMethods;
    }

    public static bool CanReverseAccountingEntries(
        IEnumerable<string> roleCodes,
        IReadOnlyCollection<string>? permissionCodes = null) =>
        permissionCodes is null or { Count: 0 }
            ? roleCodes.Contains(Admin, StringComparer.OrdinalIgnoreCase)
                || roleCodes.Contains(ChiefAccountant, StringComparer.OrdinalIgnoreCase)
            : permissionCodes.Contains("ACCOUNTING_ENTRIES_ANNULATION", StringComparer.OrdinalIgnoreCase);

    public static bool CanManageRoles(IEnumerable<string> roleCodes) =>
        roleCodes.Contains(Admin, StringComparer.OrdinalIgnoreCase)
        || roleCodes.Contains(Management, StringComparer.OrdinalIgnoreCase);

    public static AppFeature GetFeature(AdminPage page) => page switch
    {
        AdminPage.Structure => AppFeature.Structure,
        AdminPage.UsersRoles => AppFeature.UsersRoles,
        AdminPage.Audit => AppFeature.Audit,
        AdminPage.FiscalPeriods => AppFeature.FiscalPeriods,
        AdminPage.Numbering => AppFeature.Numbering,
        AdminPage.TaxesPayments => AppFeature.Taxes,
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    public static AppFeature GetFeature(BusinessPage page) => page switch
    {
        BusinessPage.Clients or BusinessPage.Suppliers or BusinessPage.TierDetails =>
            AppFeature.ClientsSuppliers,
        BusinessPage.Articles => AppFeature.Catalogue,
        BusinessPage.InvoiceEditor or BusinessPage.InvoiceDetails => AppFeature.Invoices,
        BusinessPage.CreditNotes or BusinessPage.AdvanceInvoices =>
            AppFeature.CreditNotesAndAdvances,
        BusinessPage.Quotes or BusinessPage.QuoteEditor or BusinessPage.RecurringContracts =>
            AppFeature.QuotesAndRecurringContracts,
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    public static AppFeature GetFeature(FinancePage page) => page switch
    {
        FinancePage.TreasuryAccounts => AppFeature.TreasuryAccounts,
        FinancePage.Payments or FinancePage.PaymentEntry or FinancePage.PaymentDetails =>
            AppFeature.Payments,
        FinancePage.PaymentIncidents => AppFeature.PaymentIncidents,
        FinancePage.AccountPlan => AppFeature.AccountPlan,
        FinancePage.Journals => AppFeature.Journals,
        FinancePage.AccountingEntries or FinancePage.EntryEditor or FinancePage.EntryDetails =>
            AppFeature.AccountingEntries,
        FinancePage.Lettrage => AppFeature.Reconciliation,
        FinancePage.Statements => AppFeature.Statements,
        _ => throw new ArgumentOutOfRangeException(nameof(page))
    };

    private static string GetPermissionFeatureCode(AppFeature feature) => feature switch
    {
        AppFeature.Dashboard => "DASHBOARD",
        AppFeature.Structure => "STRUCTURE",
        AppFeature.UsersRoles => "USERS_ROLES",
        AppFeature.Audit => "AUDIT",
        AppFeature.FiscalPeriods => "FISCAL_PERIODS",
        AppFeature.Numbering => "NUMBERING",
        AppFeature.CurrenciesAndExchangeRates => "CURRENCIES",
        AppFeature.Taxes => "TAXES",
        AppFeature.PaymentMethods => "PAYMENT_METHODS",
        AppFeature.ClientsSuppliers => "CLIENTS_SUPPLIERS",
        AppFeature.Catalogue => "CATALOGUE",
        AppFeature.Invoices => "INVOICES",
        AppFeature.CreditNotesAndAdvances => "CREDIT_NOTES",
        AppFeature.QuotesAndRecurringContracts => "QUOTES",
        AppFeature.TreasuryAccounts => "TREASURY_ACCOUNTS",
        AppFeature.Payments => "PAYMENTS",
        AppFeature.PaymentIncidents => "PAYMENT_INCIDENTS",
        AppFeature.AccountPlan => "ACCOUNT_PLAN",
        AppFeature.Journals => "JOURNALS",
        AppFeature.AccountingEntries => "ACCOUNTING_ENTRIES",
        AppFeature.Reconciliation => "RECONCILIATION",
        AppFeature.Statements => "STATEMENTS",
        AppFeature.Profile => "PROFILE",
        _ => throw new ArgumentOutOfRangeException(nameof(feature))
    };

    private static IReadOnlyDictionary<AppFeature, Dictionary<string, PageAccess>> CreatePermissions()
    {
        var permissions = Enum.GetValues<AppFeature>()
            .ToDictionary(feature => feature, _ => new Dictionary<string, PageAccess>(
                StringComparer.OrdinalIgnoreCase));

        void Grant(AppFeature feature, PageAccess access, params string[] roles)
        {
            foreach (var role in roles)
            {
                permissions[feature][role] = access;
            }
        }

        foreach (var feature in Enum.GetValues<AppFeature>())
        {
            Grant(feature, PageAccess.Full, Admin);
        }

        Grant(AppFeature.Dashboard, PageAccess.ReadOnly, Admin);
        Grant(AppFeature.Audit, PageAccess.ReadOnly, Admin);
        Grant(AppFeature.Profile, PageAccess.Full,
            ChiefAccountant, Accountant, BillingAgent, Treasurer, Management, Auditor);

        Grant(AppFeature.Dashboard, PageAccess.ReadOnly,
            ChiefAccountant, Accountant, BillingAgent, Treasurer, Management, Auditor);

        Grant(AppFeature.Structure, PageAccess.Full, ChiefAccountant);
        Grant(AppFeature.Structure, PageAccess.ReadOnly, Management, Auditor);
        Grant(AppFeature.UsersRoles, PageAccess.ReadOnly, Auditor);
        Grant(AppFeature.Audit, PageAccess.ReadOnly, ChiefAccountant, Auditor);

        Grant(AppFeature.FiscalPeriods, PageAccess.Full, ChiefAccountant);
        Grant(AppFeature.FiscalPeriods, PageAccess.ReadOnly, Accountant, Management, Auditor);
        Grant(AppFeature.Numbering, PageAccess.Full, ChiefAccountant);
        Grant(AppFeature.Numbering, PageAccess.ReadOnly, Auditor);

        Grant(AppFeature.CurrenciesAndExchangeRates, PageAccess.Full,
            ChiefAccountant, Accountant);
        Grant(AppFeature.CurrenciesAndExchangeRates, PageAccess.ReadOnly,
            BillingAgent, Treasurer, Auditor);

        Grant(AppFeature.Taxes, PageAccess.Full,
            ChiefAccountant, Accountant, BillingAgent, Treasurer, Auditor);
        Grant(AppFeature.PaymentMethods, PageAccess.Full, ChiefAccountant, Accountant);
        Grant(AppFeature.PaymentMethods, PageAccess.ReadOnly, BillingAgent, Treasurer, Auditor);

        Grant(AppFeature.ClientsSuppliers, PageAccess.Full,
            ChiefAccountant, Accountant, BillingAgent);
        Grant(AppFeature.ClientsSuppliers, PageAccess.ReadOnly, Treasurer, Management, Auditor);
        Grant(AppFeature.Catalogue, PageAccess.Full, ChiefAccountant, Accountant, BillingAgent);
        Grant(AppFeature.Catalogue, PageAccess.ReadOnly, Management, Auditor);

        Grant(AppFeature.Invoices, PageAccess.Full,
            ChiefAccountant, Accountant, BillingAgent, Treasurer, Management, Auditor);
        Grant(AppFeature.CreditNotesAndAdvances, PageAccess.Full,
            ChiefAccountant, Accountant, BillingAgent, Auditor);
        Grant(AppFeature.CreditNotesAndAdvances, PageAccess.ReadOnly, Treasurer, Management);
        Grant(AppFeature.QuotesAndRecurringContracts, PageAccess.Full,
            ChiefAccountant, BillingAgent);
        Grant(AppFeature.QuotesAndRecurringContracts, PageAccess.ReadOnly,
            Accountant, Management, Auditor);

        Grant(AppFeature.TreasuryAccounts, PageAccess.Full, ChiefAccountant, Treasurer);
        Grant(AppFeature.TreasuryAccounts, PageAccess.ReadOnly, Accountant, Management, Auditor);
        Grant(AppFeature.Payments, PageAccess.Full, ChiefAccountant, Treasurer);
        Grant(AppFeature.Payments, PageAccess.ReadOnly, Accountant, BillingAgent, Management, Auditor);
        Grant(AppFeature.PaymentIncidents, PageAccess.Full, ChiefAccountant, Treasurer);
        Grant(AppFeature.PaymentIncidents, PageAccess.ReadOnly, Accountant, BillingAgent, Auditor);

        Grant(AppFeature.AccountPlan, PageAccess.Full, ChiefAccountant, Accountant);
        Grant(AppFeature.AccountPlan, PageAccess.ReadOnly, Management, Auditor);
        Grant(AppFeature.Journals, PageAccess.Full, ChiefAccountant, Accountant);
        Grant(AppFeature.Journals, PageAccess.ReadOnly, Auditor);
        Grant(AppFeature.AccountingEntries, PageAccess.Full, ChiefAccountant);
        Grant(AppFeature.AccountingEntries, PageAccess.ReadOnly, Management, Auditor);
        Grant(AppFeature.Reconciliation, PageAccess.Full, ChiefAccountant, Accountant);
        Grant(AppFeature.Reconciliation, PageAccess.ReadOnly, Treasurer, Auditor);
        Grant(AppFeature.Statements, PageAccess.Full, ChiefAccountant, Accountant);
        Grant(AppFeature.Statements, PageAccess.ReadOnly, Management, Auditor);

        return permissions;
    }
}
