using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons.EntitiesErrorMessages;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class LoanRequestValidator : AbstractValidator<LoanRequestDto>
    {
        public LoanRequestValidator()
        {
            RuleFor(x => x.Amount)
                .Must(x => x > 0)
                .WithMessage(LoanRequestErrorMessages.Amount);

            RuleFor(x => x.Interest)
                .Must(x => x > 0)
                .WithMessage(LoanRequestErrorMessages.Interest);

            RuleFor(x => x.TermInMonths)
                .Must(x => x > 0)
                .WithMessage(LoanRequestErrorMessages.TermsInMonths);

            RuleFor(x => x.StartDate)
                .Must(x => x == DateTime.MinValue)
                .WithMessage(LoanRequestErrorMessages.StartDate);

            RuleFor(x => x.EndDate)
                .Must(x => x == DateTime.MinValue)
                .WithMessage(LoanRequestErrorMessages.EndDate);

            RuleFor(x => x.CustomerId)
                .Must(x => x > 0)
                .WithMessage(LoanRequestErrorMessages.Customer);

            RuleFor(x => x.EmployeeId)
                .Must(x => x > 0)
                .WithMessage(LoanRequestErrorMessages.Employee);
        }

        protected override bool PreValidate(ValidationContext<LoanRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, LoanRequestErrorMessages.LoanRequestObject));
                return false;
            }
            return true;
        }
    }
}
