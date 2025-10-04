using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace Loan_Backend_Models.Schema.Auth
{
    public class User : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(50)]
        public required string Username { get; set; }

        [StringLength(50)]
        public required string Password { get; set; }

        [StringLength(10)]
        public required string Status { get; set; }

        public long Rol_Id { get; set; }

        public long LenderEmployee_Id { get; set; }


        [ForeignKey("Rol_Id")]
        public required Rol Rol { get; set; }
        [ForeignKey("LenderEmployee_Id")]
        public required LenderEmployee LenderEmployee { get; set; }
    }
}
