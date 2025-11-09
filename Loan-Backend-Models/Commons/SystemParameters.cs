namespace Loan_Backend_Models.Commons
{
    public static class SystemParameters
    {
        public static readonly string DatabaseConnectionTypeState = "MySqlServerActiveConnection";
        public static readonly string DatabaseMySqlConnectionstring = "LoanMySQLConnection";
        public static readonly string DatabaseSqlServerConnectionstring = "LoanSQLServerConnection";
        public const string EndpointsPrefix = "api/[controller]";

        public static readonly string PaymentReceiptType = "Payment";
        public static readonly string PaymentPlanReceiptType = "PaymentPlan";

        public static readonly string DefaultUser = "System";

        public static readonly long EmployeeRoleId = 2;
        public static readonly long CompanyRoleId = 3;
        public static readonly long BaseUserRoleId = 4; 

        public const string EmployeeRequestCreated = "Request created and sent to Lender.";
        public const string EmployeeRequestProcessed = "Request processed by Lender.";
    }
}
