using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Schema.Auth;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class LenderEmployee : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(50)]
        public required string Name { get; set; }

        [StringLength(50)]
        public required string Lastname { get; set; }

        [StringLength(100)]
        public required string Address { get; set; }

        [StringLength(15)]
        public required string Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        public decimal TotalCashAvalaible { get; set; }

        public decimal TotalProfitabiility { get; set; }

        public long Lender_Id { get; set; }


        [ForeignKey("Lender_Id")]
        public required Lender Lender { get; set; }
        public IEnumerable<LoanCustomer>? LoanCustomers { get; set; }
        public required User User { get; set; }
    }
}
