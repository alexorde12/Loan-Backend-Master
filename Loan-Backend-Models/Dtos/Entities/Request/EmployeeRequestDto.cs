namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class EmployeeRequestDto
    {
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public decimal TotalCashAvalaible { get; set; }
        public long Lender_Id { get; set; }
        public string? User { get; set; }
    }
}
