using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons.EntitiesErrorMessages;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class CustomerRequestValidator : AbstractValidator<CustomerRequestDto>
    {
        public CustomerRequestValidator()
        {
            RuleFor(x => x.Name)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(CustomerRequestErrorMessages.Name);

            RuleFor(x => x.Lastname)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(CustomerRequestErrorMessages.LastName);

            RuleFor(x => x.Address)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(CustomerRequestErrorMessages.Address);

            RuleFor(x => x.Phone)
                .Must(x => !string.IsNullOrEmpty(x))
                .WithMessage(CustomerRequestErrorMessages.Phone);
        }

        protected override bool PreValidate(ValidationContext<CustomerRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, CustomerRequestErrorMessages.CustomerRequestObject));
                return false;
            }
            return true;
        }
    }
}
