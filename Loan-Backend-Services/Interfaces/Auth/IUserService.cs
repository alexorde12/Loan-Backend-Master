namespace Loan_Backend_Services.Interfaces.Auth
{
    public interface IUserService
    {
        Task<bool> IsUserActiveAsync(string usernameFromToken);
    }
}
