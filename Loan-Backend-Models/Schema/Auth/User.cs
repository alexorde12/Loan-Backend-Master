using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema.Auth
{
    public class User : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(50)]
        public required string Username { get; set; }

        [StringLength(100)]
        public required string Password { get; set; }

        [StringLength(10)]
        public required string Status { get; set; }

        public long RolId { get; set; }

        public long? LenderEmployeeId { get; set; }


        [ForeignKey("RolId")]
        public Role? Rol { get; set; }
        [ForeignKey("LenderEmployeeId")]
        public LenderEmployee? LenderEmployee { get; set; }
        public Lender? Lender { get; set; }
    }
}
