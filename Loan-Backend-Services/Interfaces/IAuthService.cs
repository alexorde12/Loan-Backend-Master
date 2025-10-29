namespace Loan_Backend_Services.Interfaces
{
    public interface IAuthService
    {
        string GenerateJwtToken(string username, string role);
        string GenerateRefreshToken();
    }
}
