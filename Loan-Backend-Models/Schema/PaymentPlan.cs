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

        public long FileId { get; set; }

        public long? LoanCustomerId { get; set; }


        [ForeignKey("FileId")]
        public File? File { get; set; }
        [ForeignKey("LoanCustomerId")]
        public LoanCustomer? LoanCustomer { get; set; }
    }
}
