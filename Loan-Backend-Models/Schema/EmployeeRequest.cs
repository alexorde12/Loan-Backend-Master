using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loan_Backend_Models.Schema
{
    public class EmployeeRequest : Audit
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long EmployeeId { get; set; }

        public long LenderId { get; set; }

        public required string Status { get; set; }

        public required string Response { get; set; }
    }
}
