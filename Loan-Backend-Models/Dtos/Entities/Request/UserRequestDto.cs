using Loan_Backend_Models.Dtos.Transactions;

namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class UserRequestDto
    {
        public required string Email { get; set; }
        public required string Password { get; set; }
        public string? Role { get; set; }
        public string? User { get; set; }
        public PersonalInfoDto? PersonalInfo { get; set; }
    }
}
