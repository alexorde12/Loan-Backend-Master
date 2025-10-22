namespace Loan_Backend_Models.Schema
{
    public class LoanDocument
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public long LoanId { get; set; }


        public required Loan Loan { get; set; }
    }
}
