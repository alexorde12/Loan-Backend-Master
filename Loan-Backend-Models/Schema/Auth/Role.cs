using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema.Auth
{
    public class Role : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(20)]
        public required string Name { get; set; }

        [StringLength(100)]
        public required string Lastname { get; set; }


        public User? User { get; set; }
    }
}
