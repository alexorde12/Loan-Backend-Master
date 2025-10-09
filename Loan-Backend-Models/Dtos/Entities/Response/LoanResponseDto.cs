namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class LoanResponseDto
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public decimal Interest { get; set; }
        public int TermInMonths { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
