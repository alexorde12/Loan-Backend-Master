using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class PaymentRepository(LoanAppContext context) : IPaymentRepository
    {
        public async Task<Payment> Add(Payment payment)
        {
            context.Payments.Add(payment);
            await context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetById(long id)
        {
            return await context.Payments
                .Include(x => x.Receipt)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Payment> Update(Payment payment)
        {
            context.Payments.Update(payment);
            await context.SaveChangesAsync();
            return payment;
        }
    }
}
