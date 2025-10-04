using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;

namespace Loan_Backend_DataAccess.Repositories
{
    public class PaymentPlanRepository(LoanAppContext context) : IPaymentPlanRepository
    {
        public async Task<PaymentPlan> Add(PaymentPlan paymentPlan)
        {
            context.PaymentPlans.Add(paymentPlan);
            await context.SaveChangesAsync();
            return paymentPlan;
        }

        public async Task<PaymentPlan?> GetById(long id)
        {
            return await context.PaymentPlans
                .FindAsync(id);
        }
    }
}
