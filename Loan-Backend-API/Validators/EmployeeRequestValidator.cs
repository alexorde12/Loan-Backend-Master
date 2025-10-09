using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class EmployeeRequestValidator : AbstractValidator<EmployeeRequestDto>
    {
        public EmployeeRequestValidator()
        {
            RuleFor(x => x.Name)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(EmployeeRequestErrorMessages.Name);

            RuleFor(x => x.Lastname)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(EmployeeRequestErrorMessages.LastName);

            RuleFor(x => x.Address)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(EmployeeRequestErrorMessages.Address);

            RuleFor(x => x.Phone)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(EmployeeRequestErrorMessages.Phone);

            RuleFor(x => x.TotalCashAvalaible)
                .Must(x => x > 0)
                .WithMessage(EmployeeRequestErrorMessages.TotalCashAvalaible);

            RuleFor(x => x.Lender_Id)
                .Must(x => x > 0)
                .WithMessage(EmployeeRequestErrorMessages.Lender);
        }

        protected override bool PreValidate(ValidationContext<EmployeeRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, EmployeeRequestErrorMessages.EmployeeRequestObject));
                return false;
            }
            return true;
        }
    }
}
