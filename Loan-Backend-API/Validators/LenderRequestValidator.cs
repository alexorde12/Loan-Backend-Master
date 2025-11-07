using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons.EntitiesErrorMessages;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class LenderRequestValidator : AbstractValidator<LenderRequestDto>
    {
        public LenderRequestValidator()
        {
            RuleFor(x => x.Username)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(LenderRequestErrorMessages.Username);

            RuleFor(x => x.Name)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(LenderRequestErrorMessages.Name);

            RuleFor(x => x.Phone)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(LenderRequestErrorMessages.Phone);
        }

        protected override bool PreValidate(ValidationContext<LenderRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, LenderRequestErrorMessages.LenderRequestObject));
                return false;
            }
            return true;
        }
    }
}
