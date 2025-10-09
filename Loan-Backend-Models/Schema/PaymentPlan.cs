using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class PaymentPlan : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long Document_Id { get; set; }

        public long? LoanCustomer_Id { get; set; }


        [ForeignKey("Document_Id")]
        public Document? Document { get; set; }
        [ForeignKey("LoanCustomer_Id")]
        public LoanCustomer? LoanCustomer { get; set; }
    }
}
