namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class PaymentResponseDto
    {
        public string? CustomerName { get; set; }
        public long? LoanId { get; set; }
        public decimal? AmountPaid { get; set; }
        public string? OperationMessage { get; set; }
        public bool OperationSuccesfull { get; set; }
    }
}
