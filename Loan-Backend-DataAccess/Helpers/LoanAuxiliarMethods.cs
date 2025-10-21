namespace Loan_Backend_DataAccess.Helpers
{
    public static class LoanAuxiliarMethods
    {
        public static decimal CalculateMonthlyFee(decimal amount, decimal interest, int termInMonths)
        {
            if (termInMonths <= 0)
            {
                throw new ArgumentException("Term in months must be greater than zero.");
            }
            decimal monthlyInterestRate = interest / 100 / 12;
            decimal fee = amount * monthlyInterestRate / (1 - (decimal)Math.Pow((double)(1 + monthlyInterestRate), -termInMonths));
            return Math.Round(fee, 2);
        }
    }
}
