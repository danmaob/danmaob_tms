using System.Collections.Generic;

namespace DanmaobTms.Domain.Authorization;

public static class RoleTemplates
{
    public const string AdministratorName = "Administrador";

    public const string TrafficName = "Tr\u00e1fico";

    public const string MonitorName = "Monitorista";

    public const string BillingName = "Facturaci\u00f3n";

    public const string CollectionsName = "Cobranza";

    public const string SettlementsName = "Liquidaciones";

    public const string ViewerName = "Consulta";

    private static readonly IReadOnlyList<string> Traffic =
    [
        Permissions.CompanyView,
        Permissions.BranchesView,
        Permissions.CustomersView,
        Permissions.RoutesView,
        Permissions.RoutesManage,
        Permissions.RatesView,
        Permissions.VehiclesView,
        Permissions.VehiclesManage,
        Permissions.DriversView,
        Permissions.DriversManage,
        Permissions.OrdersView,
        Permissions.OrdersManage,
        Permissions.OrdersCancel,
        Permissions.TripsView,
        Permissions.TripsDispatch,
        Permissions.TripsCancel,
        Permissions.MonitoringView,
    ];

    private static readonly IReadOnlyList<string> Monitor =
    [
        Permissions.RoutesView,
        Permissions.VehiclesView,
        Permissions.DriversView,
        Permissions.TripsView,
        Permissions.MonitoringView,
        Permissions.MonitoringRecord,
    ];

    private static readonly IReadOnlyList<string> Billing =
    [
        Permissions.CompanyView,
        Permissions.BranchesView,
        Permissions.CustomersView,
        Permissions.RatesView,
        Permissions.OrdersView,
        Permissions.TripsView,
        Permissions.InvoicesView,
        Permissions.InvoicesPrepare,
        Permissions.InvoicesStamp,
        Permissions.InvoicesCancel,
        Permissions.ReceivablesView,
    ];

    private static readonly IReadOnlyList<string> Collections =
    [
        Permissions.CompanyView,
        Permissions.CustomersView,
        Permissions.CustomersManage,
        Permissions.RatesView,
        Permissions.OrdersView,
        Permissions.InvoicesView,
        Permissions.ReceivablesView,
        Permissions.ReceivablesLoadDocuments,
        Permissions.PaymentsRecord,
        Permissions.CreditManageLimits,
    ];

    private static readonly IReadOnlyList<string> Settlements =
    [
        Permissions.CompanyView,
        Permissions.DriversView,
        Permissions.SuppliersView,
        Permissions.SuppliersManage,
        Permissions.TripsView,
        Permissions.AdvancesView,
        Permissions.AdvancesManage,
        Permissions.ExpensesView,
        Permissions.ExpensesManage,
        Permissions.ExpensesAuthorize,
        Permissions.SettlementsView,
        Permissions.SettlementsManage,
        Permissions.SettlementsMarkPaid,
    ];

    private static readonly IReadOnlyList<string> Viewer =
    [
        Permissions.CompanyView,
        Permissions.BranchesView,
        Permissions.CustomersView,
        Permissions.RoutesView,
        Permissions.RatesView,
        Permissions.VehiclesView,
        Permissions.DriversView,
        Permissions.SuppliersView,
        Permissions.OrdersView,
        Permissions.TripsView,
        Permissions.MonitoringView,
        Permissions.InvoicesView,
        Permissions.ReceivablesView,
        Permissions.AdvancesView,
        Permissions.ExpensesView,
        Permissions.SettlementsView,
    ];

    public static IReadOnlyList<RoleTemplate> All { get; } =
    [
        new RoleTemplate(TrafficName, Traffic),
        new RoleTemplate(MonitorName, Monitor),
        new RoleTemplate(BillingName, Billing),
        new RoleTemplate(CollectionsName, Collections),
        new RoleTemplate(SettlementsName, Settlements),
        new RoleTemplate(ViewerName, Viewer),
    ];
}
