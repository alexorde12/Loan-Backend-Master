namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class PartialEmployeeResponseDto
    {
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public required string Username { get; set; }
        public required string Role { get; set; }
        public required string Status { get; set; }
        public long EmployeeRequestId { get; set; }
        public  string? EmployeeRequestStatus { get; set; }
        public string? EmployeeRequestResponse { get; set; }
    }
}
