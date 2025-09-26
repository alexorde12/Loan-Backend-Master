namespace Loan_Backend_Models.Commons
{
    public class Audit
    {
        public DateTime CreatedDate { get; set; }
        public required string CreatedUser { get; set; }
        public DateTime ModifiedDate { get; set; }
        public required string ModifiedUser { get; set; }
    }
}
