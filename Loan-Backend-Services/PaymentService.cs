using Loan_Backend_DataAccess.Mappers;
using Loan_Backend_DataAccess.Repositories.Interfaces;
using Loan_Backend_Models.Dtos.Entities.Request;
using Loan_Backend_Models.Dtos.Entities.Response;
using Loan_Backend_Services.Helpers;
using Loan_Backend_Services.Interfaces;

namespace Loan_Backend_Services
{
    public class PaymentService(ILoanRepository loanRepository,
        ILoanCustomerRepository loanCustomerRepository,
        IPaymentRepository paymentRepository,
        IRecepitRepository recepitRepository) : IPaymentService
    {
        public async Task<PaymentResponseDto> AddPayment(PaymentRequestDto request)
        {
            PaymentResponseDto response = new();

            var loanInfo = await loanCustomerRepository.GetByLoanId(request.Loan_Id);

            if (loanInfo == null)
            {
                response.OperationMessage = "There is not Loan information.";
                return null!;
            }

            if (loanInfo?.Loan.Fee != request.AmountPaid)
            {
                response.OperationMessage = "Incoming fee is not equal to the one recorded in the Loan.";
                return null!;
            }

            var paymentPrepareModel = loanInfo?.Loan.ToPaymentTransactionModel(request.AmountPaid);
            var paymentDetails = PaymentAuxiliarMethods.RegisterPayment(paymentPrepareModel!);

            var paymentEntity = paymentDetails.ToPaymentDbModel(loanInfo!.Loan, request.User);
            await paymentRepository.Add(paymentEntity);

            loanInfo.Loan.Balance = paymentDetails.NewPendingAmount;
            await loanRepository.Update(loanInfo.Loan);

            var receiptModel = paymentEntity.ToReceiptDbModel($"{loanInfo.Customer.Name} {loanInfo.Customer.Lastname}",
                loanInfo.Loan.Id, request.User!);

            await recepitRepository.Add(receiptModel);

            response.CustomerName = $"{loanInfo.Customer.Name} {loanInfo.Customer.Lastname}";
            response.LoanId = loanInfo.Loan.Id;
            response.AmountPaid = paymentEntity.AmountPaid;
            response.OperationMessage = $"Loan {loanInfo.Loan.Id} was applied succesfully, Payment Id {paymentEntity.Id}.";
            response.OperationSuccesfull = true;

            return response;
        }
    }
}
