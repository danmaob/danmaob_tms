using System.Collections.Generic;

namespace DanmaobTms.Domain.Authorization;

public static class Permissions
{
    public const string CompanyView = "Company.View";

    public const string CompanyEdit = "Company.Edit";

    public const string BranchesView = "Branches.View";

    public const string BranchesManage = "Branches.Manage";

    public const string UsersView = "Users.View";

    public const string UsersManage = "Users.Manage";

    public const string RolesView = "Roles.View";

    public const string RolesManage = "Roles.Manage";

    public const string AuditView = "Audit.View";

    public const string CustomersView = "Customers.View";

    public const string CustomersManage = "Customers.Manage";

    public const string RoutesView = "Routes.View";

    public const string RoutesManage = "Routes.Manage";

    public const string RatesView = "Rates.View";

    public const string RatesManage = "Rates.Manage";

    public const string VehiclesView = "Vehicles.View";

    public const string VehiclesManage = "Vehicles.Manage";

    public const string DriversView = "Drivers.View";

    public const string DriversManage = "Drivers.Manage";

    public const string SuppliersView = "Suppliers.View";

    public const string SuppliersManage = "Suppliers.Manage";

    public const string OrdersView = "Orders.View";

    public const string OrdersManage = "Orders.Manage";

    public const string OrdersCancel = "Orders.Cancel";

    public const string OrdersChangePrice = "Orders.ChangePrice";

    public const string TripsView = "Trips.View";

    public const string TripsDispatch = "Trips.Dispatch";

    public const string TripsCancel = "Trips.Cancel";

    public const string TripsDispatchWithExpiredDocument = "Trips.DispatchWithExpiredDocument";

    public const string MonitoringView = "Monitoring.View";

    public const string MonitoringRecord = "Monitoring.Record";

    public const string InvoicesView = "Invoices.View";

    public const string InvoicesPrepare = "Invoices.Prepare";

    public const string InvoicesStamp = "Invoices.Stamp";

    public const string InvoicesCancel = "Invoices.Cancel";

    public const string FiscalSettingsManage = "FiscalSettings.Manage";

    public const string ReceivablesView = "Receivables.View";

    public const string ReceivablesLoadDocuments = "Receivables.LoadDocuments";

    public const string PaymentsRecord = "Payments.Record";

    public const string CreditManageLimits = "Credit.ManageLimits";

    public const string CreditAuthorizeException = "Credit.AuthorizeException";

    public const string AdvancesView = "Advances.View";

    public const string AdvancesManage = "Advances.Manage";

    public const string ExpensesView = "Expenses.View";

    public const string ExpensesManage = "Expenses.Manage";

    public const string ExpensesAuthorize = "Expenses.Authorize";

    public const string SettlementsView = "Settlements.View";

    public const string SettlementsManage = "Settlements.Manage";

    public const string SettlementsMarkPaid = "Settlements.MarkPaid";

    public const string SettlementsApprove = "Settlements.Approve";

    public static IReadOnlyList<string> All { get; } =
    [
    CompanyView,
    CompanyEdit,
    BranchesView,
    BranchesManage,
    UsersView,
    UsersManage,
    RolesView,
    RolesManage,
    AuditView,
    CustomersView,
    CustomersManage,
    RoutesView,
    RoutesManage,
    RatesView,
    RatesManage,
    VehiclesView,
    VehiclesManage,
    DriversView,
    DriversManage,
    SuppliersView,
    SuppliersManage,
    OrdersView,
    OrdersManage,
    OrdersCancel,
    OrdersChangePrice,
    TripsView,
    TripsDispatch,
    TripsCancel,
    TripsDispatchWithExpiredDocument,
    MonitoringView,
    MonitoringRecord,
    InvoicesView,
    InvoicesPrepare,
    InvoicesStamp,
    InvoicesCancel,
    FiscalSettingsManage,
    ReceivablesView,
    ReceivablesLoadDocuments,
    PaymentsRecord,
    CreditManageLimits,
    CreditAuthorizeException,
    AdvancesView,
    AdvancesManage,
    ExpensesView,
    ExpensesManage,
    ExpensesAuthorize,
    SettlementsView,
    SettlementsManage,
    SettlementsMarkPaid,
    SettlementsApprove,
    ];

}
