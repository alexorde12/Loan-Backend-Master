using FluentValidation;
using FluentValidation.Results;
using Loan_Backend_Models.Commons.EntitiesErrorMessages;
using Loan_Backend_Models.Dtos.Entities.Request;

namespace Loan_Backend_API.Validators
{
    public class PaymentRequestValidator : AbstractValidator<PaymentRequestDto>
    {
        public PaymentRequestValidator()
        {
            RuleFor(x => x.Loan_Id)
                .Must(x => x > 0)
                .WithMessage(PaymentRequestErrorMessages.Loan);

            RuleFor(x => x.AmountPaid)
                .Must(x => x > 0)
                .WithMessage(PaymentRequestErrorMessages.Amount);
        }

        protected override bool PreValidate(ValidationContext<PaymentRequestDto> context, ValidationResult result)
        {
            if (context.InstanceToValidate == null)
            {
                result.Errors.Add(new ValidationFailure(string.Empty, PaymentRequestErrorMessages.PaymentRequestObject));
                return false;
            }
            return true;
        }
    }
}
