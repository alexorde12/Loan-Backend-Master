using Loan_Backend_Models.Schema.Auth;

namespace Loan_Backend_DataAccess.Repositories.Interfaces.Auth
{
    public interface IRolRepository
    {
        Task<Rol> Add(Rol rol);
        Task<Rol> Update(Rol rol);
        Task<Rol?> GetById(long id);
        Task<IEnumerable<Rol>> GetAll();
    }
}
