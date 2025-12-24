using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess.Repositories
{
    public class UserRepository(LoanAppContext context) : IUserRepository
    {
        public async Task<User> Add(User user)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetAll()
        {
            return await context.Users
                .Include(x => x.Rol)
                .Include(x => x.LenderEmployee)
                .ToListAsync();
        }

        public async Task<User?> Get(string username)
        {
            return await context.Users
                .Include(x => x.Rol)
                .Include(x => x.Lender)
                .Include(x => x.LenderEmployee)
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<User?> GetUserStatus(string username)
        {
            return await context.Users
                .Include(x => x.Rol)
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<User> Update(User user)
        {
            _ = await context.Users
                .AsNoTracking() 
                .FirstOrDefaultAsync(u => u.Id == user.Id) ?? throw new KeyNotFoundException($"User with ID {user.Id} not found.");
            
            context.Users.Attach(user);
            context.Entry(user).State = EntityState.Modified;

            try
            {
                await context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException(
                    "Ocurrió un error al guardar los cambios en la base de datos.", ex);
            }

            return user;
        }
    }
}
