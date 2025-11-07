using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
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
            _ = await context.Payments
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == payment.Id) ?? throw new KeyNotFoundException($"Payment with ID {payment.Id} not found.");

            context.Payments.Attach(payment);
            context.Entry(payment).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return payment;
        }
    }
}
