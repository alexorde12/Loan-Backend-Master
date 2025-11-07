using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class RolRepository(LoanAppContext context) : IRolRepository
    {
        public async Task<Role> Add(Role rol)
        {
            context.Roles.Add(rol);
            await context.SaveChangesAsync();
            return rol;
        }

        public async Task<IEnumerable<Role>> GetAll()
        {
            return await context.Roles.ToListAsync();
        }

        public async Task<Role?> GetById(long id)
        {
            return await context.Roles.FindAsync(id);
        }

        public async Task<Role> Update(Role rol)
        {
            _ = await context.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == rol.Id) ?? throw new KeyNotFoundException($"Role with ID {rol.Id} not found.");

            context.Roles.Attach(rol);
            context.Entry(rol).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "An error ocurred saving changes in database.", ex);
            }

            return rol;
        }
    }
}
