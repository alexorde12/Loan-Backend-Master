using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Schema;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class EmployeeRequestRepository(LoanAppContext context) : IEmployeeRequestRepository
    {
        public async Task<EmployeeRequest> Add(EmployeeRequest employeeRequest)
        {
            context.EmployeeRequests.Add(employeeRequest);
            await context.SaveChangesAsync();
            return employeeRequest;
        }

        public async Task<bool> Delete(long id)
        {
            bool response = false;
            var entity = await context.EmployeeRequests.FindAsync(id) ?? throw new InvalidOperationException(
                    "An error ocurred deleting entity in database. Entity not found.");

            context.EmployeeRequests.Remove(entity);
            await context.SaveChangesAsync();
            response = true;
            return response;
        }

        public async Task<IEnumerable<EmployeeRequest>> GetAllByLender(long lenderId)
        {
            return await context.EmployeeRequests
                .Where(er => er.LenderId == lenderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<EmployeeRequest>> GetAllByEmployee(long employeeId)
        {
            return await context.EmployeeRequests
                .Where(er => er.EmployeeId == employeeId)
                .ToListAsync();
        }

        public async Task<EmployeeRequest?> GetById(long id)
        {
            return await context.EmployeeRequests
                .FindAsync(id);
        }

        public async Task<EmployeeRequest> Update(EmployeeRequest employeeRequest)
        {
            _ = await context.EmployeeRequests
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == employeeRequest.Id) ?? throw new KeyNotFoundException($"Request with ID {employeeRequest.Id} not found.");

            context.EmployeeRequests.Attach(employeeRequest);
            context.Entry(employeeRequest).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return employeeRequest;
        }
    }
}
