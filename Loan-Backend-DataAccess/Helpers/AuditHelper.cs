namespace Loan_Backend_DataAccess.Helpers
{
    public static class AuditHelper
    {
        public static string DefineAuditUser(string user)
        {
            return string.IsNullOrEmpty(user) ? "system" : user;
        }
    }
}
