using Loan_Backend_Models.Commons;

namespace Loan_Backend_Models.Schema
{
    public class Document : Audit
    {
        public long Id { get; set; }
        public required string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
