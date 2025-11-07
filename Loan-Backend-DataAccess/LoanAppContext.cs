using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Microsoft.EntityFrameworkCore;

namespace Loan_Backend_DataAccess
{
    public class LoanAppContext(DbContextOptions<LoanAppContext> options) : DbContext(options)
    {
        #region Auth DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<LenderEmployee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }

        #region Business DbSets
        public DbSet<Lender> Lenders { get; set; }
        public DbSet<LenderEmployee> LenderEmployees { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<LoanCustomer> LoanCustomers { get; set; }
        public DbSet<Loan_Backend_Models.Schema.File> Files { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<PaymentPlan> PaymentPlans { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<LoanDocument> LoanDocuments { get; set; }
        public DbSet<EmployeeRequest> EmployeeRequests { get; set; }

        #endregion
    }
}
