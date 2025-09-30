namespace Loan_Backend_Services.Interfaces
{
    public interface IUserService
    {
        Task<bool> IsUserActiveAsync(string usernameFromToken);
    }
}
