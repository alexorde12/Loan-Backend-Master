using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class Receipt : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        public long PaymentId { get; set; }
        public long LoanId { get; set; }
        public required string Customer { get; set; }
        public long? FileId { get; set; }


        [ForeignKey("PaymentId")]
        public Payment? Payment { get; set; }
        [ForeignKey("DocumenId")]
        public File? File { get; set; }
    }
}
