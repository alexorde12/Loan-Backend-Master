using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class Payment : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long LoanId { get; set; }

        public decimal AmountPaid { get; set; }

        public decimal AmortizedCapital { get; set; }

        public decimal InterestPaid { get; set; }


        [ForeignKey("LoanId")]
        public Loan? Loan { get; set; }
        public Receipt? Receipt { get; set; }
    }
}
