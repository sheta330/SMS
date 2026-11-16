using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateParentValidator : AbstractValidator<CreateParentRequest>
{
    public CreateParentValidator()
    {
        RuleFor(x => x.FirstNameAr)
            .NotEmpty().WithMessage("Arabic first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LastNameAr)
            .NotEmpty().WithMessage("Arabic last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.FirstNameEn)
            .NotEmpty().WithMessage("English first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LastNameEn)
            .NotEmpty().WithMessage("English last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20);
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

public class UpdateParentValidator : AbstractValidator<UpdateParentRequest>
{
    public UpdateParentValidator()
    {
        RuleFor(x => x.FirstNameAr)
            .NotEmpty().WithMessage("Arabic first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LastNameAr)
            .NotEmpty().WithMessage("Arabic last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.FirstNameEn)
            .NotEmpty().WithMessage("English first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LastNameEn)
            .NotEmpty().WithMessage("English last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .MaximumLength(20);
        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Invalid email address.")
            .When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}
