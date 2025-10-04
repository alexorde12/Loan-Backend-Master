using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories.Interfaces
{
    public interface IPaymentPlanRepository
    {
        Task<PaymentPlan> Add(PaymentPlan paymentPlan);
        Task<PaymentPlan?> GetById(long id);
    }
}
