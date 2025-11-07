using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons.EntitiesErrorMessages;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class UserRequestValidator : AbstractValidator<UserRequestDto>
    {
        public UserRequestValidator()
        {
            RuleFor(x => x.Email)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(UserRequestErrorMessages.Email);

            RuleFor(x => x.Password)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(UserRequestErrorMessages.Password);
        }

        protected override bool PreValidate(ValidationContext<UserRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, UserRequestErrorMessages.UserRequestObject));
                return false;
            }
            return true;
        }
    }
}
