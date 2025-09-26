using Loan_Backend_Models.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class Document : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        [StringLength(200)]
        public required string TargetLocation { get; set; }

        public required string Type { get; set; }


        public Receipt? Receipt { get; set; }
    }
}
