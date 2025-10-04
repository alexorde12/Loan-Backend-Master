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
        public long Payment_Id { get; set; }
        public long Documen_Id { get; set; }


        [ForeignKey("Payment_Id")]
        public Payment? Payment { get; set; }
        [ForeignKey("Documen_Id")]
        public Document? Document { get; set; }
    }
}
