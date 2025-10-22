using Loan_Backend_Models.Dtos.Transactions;

namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class LoanRequestDto
    {
        public decimal Amount { get; set; }

        public decimal Interest { get; set; }

        public int TermInMonths { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public long CustomerId { get; set; }

        public long EmployeeId { get; set; }

        public string? User { get; set; }

        public IEnumerable<DocumentDto>? Documents { get; set; }
    }
}
