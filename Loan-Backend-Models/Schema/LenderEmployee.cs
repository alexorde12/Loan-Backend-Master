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
        public string? Address { get; set; }

        [StringLength(15)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public required string Email { get; set; }

        public decimal? TotalCashAvalaible { get; set; }

        public decimal? TotalProfitabiility { get; set; }

        public required string Status { get; set; }

        public long? LenderId { get; set; }

        public long? UserId { get; set; }


        [ForeignKey("UserId")]
        public User? User { get; set; }
        [ForeignKey("LenderId")]
        public Lender? Lender { get; set; }
        public IEnumerable<LoanCustomer>? LoanCustomers { get; set; }
    }
}
