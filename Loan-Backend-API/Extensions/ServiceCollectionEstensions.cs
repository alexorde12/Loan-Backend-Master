using FluentValidation;
using Loan_Backend_API.Validators;
using Loan_Backend_DataAccess;
using Loan_Backend_DataAccess.Repositories;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_DataAccess.Repositories.Interfaces.Auth;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Enums;
using Loan_Backend_Models.Schema;
using Loan_Backend_Models.Schema.Auth;
using Loan_Backend_Services;
using Loan_Backend_Services.Interfaces;
using Loan_Backend_Services.Interfaces.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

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
            services.AddTransient<IDocumentRepository, DocumentRepository>();
            services.AddTransient<ILoanDocumentRepository, LoanDocumentRepository>();
            services.AddTransient<IEmployeeRequestRepository, EmployeeRequestRepository>();
        }

        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddTransient<IUserService, UserService>();
            services.AddTransient<ILoanService, LoanService>();
            services.AddTransient<ICustomerService, CustomerService>();
            services.AddTransient<ILenderEmployeeService, LenderEmployeeService>();
            services.AddTransient<IPaymentService, PaymentService>();
            services.AddTransient<IAuthService, AuthService>();
            services.AddTransient<ITokenService, TokenService>();
            services.AddTransient<ILenderService, LenderService>();
            services.AddTransient<IEmployeeRequestService, EmployeeRequestService>();
        }

        public static void RegisterValidators(this IServiceCollection services)
        {
            services.AddTransient<IValidator<CustomerRequestDto>, CustomerRequestValidator>();
            services.AddTransient<IValidator<EmployeeRequestDto>, EmployeeRequestValidator>();
            services.AddTransient<IValidator<PaymentRequestDto>, PaymentRequestValidator>();
            services.AddTransient<IValidator<LoanRequestDto>, LoanRequestValidator>();
            services.AddTransient<IValidator<UserRequestDto>, UserRequestValidator>();
            services.AddTransient<IValidator<LenderRequestDto>, LenderRequestValidator>();
        }

        public static void RegisterHelpers(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher<EmployeeRequestDto>, PasswordHasher<EmployeeRequestDto>>();
            services.AddScoped<IPasswordHasher<UserRequestDto>, PasswordHasher<UserRequestDto>>();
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
                    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING") ??
                        configuration.GetConnectionString(SystemParameters.DatabaseMySqlConnectionstring);
                    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

                    options.UseSeeding((context, serviceProvider) =>
                    {
                        var dbContext = (LoanAppContext)context;

                        if (dbContext.Roles.Any())
                            return;

                        dbContext.Roles.AddRange(
                        new Role
                        {
                            Id = 1,
                            Name = "Super",
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        },
                        new Role
                        {
                            Id = 2,
                            Name = "Company",
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        },
                        new Role
                        {
                            Id = 3,
                            Name = "Employee",
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        },
                        new Role
                        {
                            Id = 4,
                            Name = "BaseUser",
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        });


                        if (dbContext.Users.Any())
                            return;

                        dbContext.Users.AddRange(
                        new User
                        {
                            Id = 1,
                            Username = "Churumaju@super.com",
                            Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                            Status = "Active",
                            RolId = 1,
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        },
                        new User
                        {
                            Id = 2,
                            Username = "acme@company.com",
                            Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                            Status = "Active",
                            RolId = 2,
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        },
                        new User
                        {
                            Id = 3,
                            Username = "jhondoe@employee.com",
                            Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                            Status = "Active",
                            RolId = 3,
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        });


                        if (dbContext.Lenders.Any())
                            return;

                        dbContext.Lenders.Add(new Lender
                        {
                            Id = 1,
                            RepresentativeName = "Principal Lender",
                            Name = "LenderCompany",
                            LastName = "Inc",
                            Phone = "987654321",
                            UserId = 2,
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        });


                        if (dbContext.LenderEmployees.Any())
                            return;

                        dbContext.LenderEmployees.Add(new LenderEmployee
                        {
                            Id = 1,
                            Name = "Jhon",
                            Lastname = "Doe",
                            Address = "123 Main St",
                            Phone = "555-1234",
                            Status = UserStatuses.Active.ToString(),
                            LenderId = 1,
                            UserId = 3,
                            CreatedDate = DateTime.Now,
                            CreatedUser = SystemParameters.DefaultUser,
                            ModifiedDate = DateTime.Now,
                            ModifiedUser = SystemParameters.DefaultUser
                        });

                        dbContext.SaveChanges();
                    });

                    //options.UseAsyncSeeding(async (context, serviceProvider, cancellationToken) =>
                    //{
                    //    var dbContext = (LoanAppContext)context;


                    //    if (await dbContext.Roles.AnyAsync(cancellationToken))
                    //        return;

                    //    await dbContext.Roles.AddRangeAsync(
                    //    new Role
                    //    {
                    //        Id = 1,
                    //        Name = "Super",
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    },
                    //    new Role
                    //    {
                    //        Id = 2,
                    //        Name = "Company",
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    },
                    //    new Role
                    //    {
                    //        Id = 3,
                    //        Name = "Employee",
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    },
                    //    new Role
                    //    {
                    //        Id = 4,
                    //        Name = "BaseUser",
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    });


                    //    if (await dbContext.Users.AnyAsync(cancellationToken))
                    //        return;

                    //    await dbContext.Users.AddRangeAsync(
                    //    new User
                    //    {
                    //        Id = 1,
                    //        Username = "Churumaju@super.com",
                    //        Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                    //        Status = "Active",
                    //        RolId = 1,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    },
                    //    new User
                    //    {
                    //        Id = 2,
                    //        Username = "acme@company.com",
                    //        Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                    //        Status = "Active",
                    //        RolId = 2,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    },
                    //    new User
                    //    {
                    //        Id = 3,
                    //        Username = "jhondoe@employee.com",
                    //        Password = "AQAAAAIAAYagAAAAEKh1Z6iuP6r1XdLJV5TfDgIlrAbn3GRKTLLaeY7GCtrm/AWCG6i6dL25OFxqQ/09ZA==",
                    //        Status = "Active",
                    //        RolId = 3,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    });


                    //    if (await dbContext.Lenders.AnyAsync(cancellationToken))
                    //        return;

                    //    await dbContext.Lenders.AddAsync(new Lender
                    //    {
                    //        Id = 1,
                    //        RepresentativeName = "Principal Lender",
                    //        Name = "LenderCompany",
                    //        LastName = "Inc",
                    //        Phone = "987654321",
                    //        UserId = 2,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    }, cancellationToken);


                    //    if (await dbContext.LenderEmployees.AnyAsync(cancellationToken))
                    //        return;

                    //    await dbContext.LenderEmployees.AddAsync(new LenderEmployee
                    //    {
                    //        Id = 1,
                    //        Name = "Jhon",
                    //        Lastname = "Doe",
                    //        Address = "123 Main St",
                    //        Phone = "555-1234",
                    //        Status = UserStatuses.Active.ToString(),
                    //        LenderId = 1,
                    //        UserId = 3,
                    //        CreatedDate = DateTime.Now,
                    //        CreatedUser = SystemParameters.DefaultUser,
                    //        ModifiedDate = DateTime.Now,
                    //        ModifiedUser = SystemParameters.DefaultUser
                    //    }, cancellationToken);

                    //    await dbContext.SaveChangesAsync(cancellationToken);
                    //});
                });
            }
        }
    }
}
