using FluentValidation;
using Loan_Backend_API.Validators;
using Loan_Backend_DataAccess;
using Loan_Backend_DataAccess.Repositories;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Services;
using Loan_Backend_Services.Interfaces;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;

namespace Loan_Backend_API.Extensions
{
    [ExcludeFromCodeCoverage]
    public static class ServiceCollectionEstensions
    {
        public static void RegisterRepositories(this IServiceCollection services)
        {
            services.AddTransient<IUserRepository, UserRepository>();
            services.AddTransient<IRolRepository, RolRepository>();
            services.AddTransient<ILenderRepository, LenderRepository>();
            services.AddTransient<ICustomerRepository, CustomerRepository>();
            services.AddTransient<ILenderEmployeeRepository, LenderEmployeeRepository>();
            services.AddTransient<ILoanRepository, LoanRepository>();
            services.AddTransient<IPaymentRepository, PaymentRepository>();
            services.AddTransient<IPaymentPlanRepository, PaymentPlanRepository>();
            services.AddTransient<IRecepitRepository, ReceiptRepository>();
            services.AddTransient<ILoanCustomerRepository, LoanCustomerRepository>();
        }

        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ILoanService, LoanService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<ILenderEmployeeService, LenderEmployeeService>();
            services.AddTransient<IPaymentService, PaymentService>();
        }

        public static void RegisterValidators(this IServiceCollection services)
        {
            services.AddTransient<IValidator<CustomerRequestDto>, CustomerRequestValidator>();
            services.AddTransient<IValidator<EmployeeRequestDto>, EmployeeRequestValidator>();
            services.AddTransient<IValidator<PaymentRequestDto>, PaymentRequestValidator>();
            services.AddTransient<IValidator<LoanRequestDto>, LoanRequestValidator>();
        }
        public static void RegisterDatabase(this IServiceCollection services, IConfigurationRoot configuration)
        {
            _ = bool.TryParse(configuration[SystemParameters.DatabaseConnectionTypeState], out var connectionTypeState);

            if (connectionTypeState)
            {
                services.AddDbContext<LoanAppContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString(SystemParameters.DatabaseSqlServerConnectionstring)));
            }
            else
            {
                services.AddDbContext<LoanAppContext>(options =>
                {
                    var connectionString = configuration.GetConnectionString(SystemParameters.DatabaseMySqlConnectionstring);
                    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
                });
            }
        }
    }
}
