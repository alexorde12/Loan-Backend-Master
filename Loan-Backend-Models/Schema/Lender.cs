using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Schema.Auth;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class Lender : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(100)]
        public string? RepresentativeName { get; set; }

        [StringLength(50)]
        public required string Name { get; set; }

        [StringLength(50)]
        public required string LastName { get; set; }

        [StringLength(15)]
        public required string Phone { get; set; }

        [StringLength(100)]
        public string? Address { get; set; }

        public long? UserId { get; set; }


        public IEnumerable<LenderEmployee>? LenderEmployees { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
