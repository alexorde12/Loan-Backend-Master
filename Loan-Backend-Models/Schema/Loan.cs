using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class Loan : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public decimal Amount { get; set; }

        public decimal Interest { get; set; }

        public int TermInMonths { get; set; }

        public decimal Fee { get; set; }

        public decimal Balance { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }


        public IEnumerable<LoanCustomer>? LoanCustomers { get; set; }
        public IEnumerable<Payment>? Payments { get; set; }
        public IEnumerable<Document>? Documents { get; set; }
    }
}
