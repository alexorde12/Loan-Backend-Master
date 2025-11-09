namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class EmployeeRequestResponseDto
    {
        public long Id { get; set; }
        public required string Status { get; set; }
        public required string Response { get; set; }
    }
}
