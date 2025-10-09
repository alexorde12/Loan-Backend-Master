namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class EmployeeRequestDto
    {
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public string? Email { get; set; }
        public decimal TotalCashAvalaible { get; set; }
        public long Lender_Id { get; set; }
        public string? User { get; set; }
    }
}
