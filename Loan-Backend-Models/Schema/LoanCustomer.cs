using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class LoanCustomer : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public long LoanId { get; set; }
        public long LenderEmployeeId { get; set; }
        public long? PaymentPlanId { get; set; }


        [ForeignKey("CustomerId")]
        public required Customer Customer { get; set; }
        [ForeignKey("LoanId")]
        public required Loan Loan { get; set; }
        [ForeignKey("LenderEmployeeId")]
        public required LenderEmployee LenderEmployee { get; set; }
        [ForeignKey("PaymentPlanId")]
        public PaymentPlan? PaymentPlan { get; set; }
    }
}
