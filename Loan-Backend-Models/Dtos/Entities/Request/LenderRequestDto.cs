namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class LenderRequestDto
    {
        public required string Username { get; set; }
        public string? RepresentativeName { get; set; }
        public required string Name { get; set; }
        public required string Lastname { get; set; }
        public required string Phone { get; set; }
    }
}
