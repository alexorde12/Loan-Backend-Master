namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class EmployeeResponseDto
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public required string Username { get; set; }
        public required string Role { get; set; }
    }
}
