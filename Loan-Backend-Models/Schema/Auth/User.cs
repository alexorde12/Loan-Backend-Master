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
        public required string Name { get; set; }

        [StringLength(50)]
        public required string Lastname { get; set; }

        [StringLength(15)]
        public required string Phone { get; set; }

        [StringLength(100)]
        public required string Email { get; set; }

        public long Rol_Id { get; set; }


        public required Rol Rol { get; set; }
    }
}
