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
        public long Customer_Id { get; set; }
        public long Loan_Id { get; set; }
        public long LenderEmployee_Id { get; set; }


        public required Customer Customer { get; set; }
        public required Loan Loan { get; set; }
        public required LenderEmployee LenderEmployee { get; set; }
        public required PaymentPlan PaymentPlan { get; set; }
    }
}
