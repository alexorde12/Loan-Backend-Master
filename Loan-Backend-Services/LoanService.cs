using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Interfaces;

namespace Loan_Backend_Services
{
    public class LoanService(ILoanRepository loanRepository,
        ILoanCustomerRepository loanCustomerRepository,
        ICustomerRepository customerRepository,
        ILenderEmployeeRepository lenderEmployeeRepository,
        IDocumentRepository documentRepository,
        ILoanDocumentRepository loanDocumentRepository) : ILoanService
    {
        public async Task<LoanResponseDto> AddLoan(LoanRequestDto request)
        {
            LoanResponseDto response = null!;
            var customer = await customerRepository.GetById(request.CustomerId);
            var employee = await lenderEmployeeRepository.GetById(request.EmployeeId);

            if (customer != null && employee != null)
            {
                var loanEntity = request.ToLoanDbModel();
                var loanSavedEntity = await loanRepository.Add(loanEntity);

                var loanCustomerEntity = request.ToLoanCustomerDbModel(customer, employee, loanSavedEntity);
                await loanCustomerRepository.Add(loanCustomerEntity);

                foreach (var document in request.Documents ?? [])
                {
                    var existingDocument = await documentRepository.GetById(document.Id);
                    if (existingDocument != null)
                    {
                        var loanDocumentEntity = document.ToLoanDocumentDbModel(loanSavedEntity);
                        await loanDocumentRepository.Add(loanDocumentEntity);
                    }
                }

                response = new LoanResponseDto
                {
                    Id = loanSavedEntity.Id,
                    Amount = loanSavedEntity.Amount,
                    Interest = loanSavedEntity.Interest,
                    TermInMonths = loanSavedEntity.TermInMonths,
                    StartDate = loanSavedEntity.StartDate,
                    EndDate = loanSavedEntity.EndDate
                };
            }

            return response;
        }
    }
}
