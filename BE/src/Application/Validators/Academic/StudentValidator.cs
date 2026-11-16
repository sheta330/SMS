using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateStudentValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentValidator()
    {
        RuleFor(x => x.NationalId)
            .NotEmpty().WithMessage("National ID is required.")
            .MaximumLength(20);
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
    }
}

public class UpdateStudentValidator : AbstractValidator<UpdateStudentRequest>
{
    public UpdateStudentValidator()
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
    }
}
