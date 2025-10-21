namespace Loan_Backend_Models.Dtos.Transactions
{
    public class PaymentTransactionDto
    {
        public decimal PendingAmount { get; set; }
        public decimal Interest { get; set; }
        public decimal MonthlyFee { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal InterestPaid { get; set; } = 0.0m;
        public decimal AmortizedCapital { get; set; } = 0.0m;
    }
}
