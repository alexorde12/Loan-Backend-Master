namespace Loan_Backend_Models.Dtos.Transactions
{
    public class PaymentTransactionResultDto
    {
        public decimal NewPendingAmount { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal AmortizedCapital { get; set; }
    }
}
