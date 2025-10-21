namespace Loan_Backend_Models.Dtos.Entities.Request
{
    public class PaymentRequestDto
    {
        public long Loan_Id { get; set; }
        public decimal AmountPaid { get; set; }
        public string? User { get; set; }
    }
}
