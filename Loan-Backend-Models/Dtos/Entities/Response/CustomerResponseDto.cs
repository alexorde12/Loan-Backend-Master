using System.ComponentModel.DataAnnotations;

namespace Loan_Backend_Models.Dtos.Entities.Response
{
    public class CustomerResponseDto
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public required string Lastname { get; set; }
    }
}
