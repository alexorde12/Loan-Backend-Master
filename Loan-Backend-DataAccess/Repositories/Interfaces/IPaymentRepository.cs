using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> Add(Payment payment);
        Task<Payment?> GetById(long id);
        Task<Payment> Update(Payment payment);
    }
}
