using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateAdmissionApplicationValidator : AbstractValidator<CreateAdmissionApplicationRequest>
{
    public CreateAdmissionApplicationValidator()
    {
        RuleFor(x => x.StudentFirstNameAr)
            .NotEmpty().WithMessage("Arabic first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StudentLastNameAr)
            .NotEmpty().WithMessage("Arabic last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StudentFirstNameEn)
            .NotEmpty().WithMessage("English first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StudentLastNameEn)
            .NotEmpty().WithMessage("English last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StudentNationalId)
            .NotEmpty().WithMessage("Student national ID is required.")
            .MaximumLength(20);
        RuleFor(x => x.GradeLevelId)
            .NotEmpty().WithMessage("Grade level is required.");
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Academic year is required.");
        RuleFor(x => x.ParentFirstNameAr)
            .NotEmpty().WithMessage("Parent Arabic first name is required.")
            .MaximumLength(100);
        RuleFor(x => x.ParentLastNameAr)
            .NotEmpty().WithMessage("Parent Arabic last name is required.")
            .MaximumLength(100);
        RuleFor(x => x.ParentPhoneNumber)
            .NotEmpty().WithMessage("Parent phone number is required.")
            .MaximumLength(20);
        RuleFor(x => x.ParentEmail)
            .EmailAddress().WithMessage("Invalid email address.")
            .When(x => !string.IsNullOrWhiteSpace(x.ParentEmail));
    }
}

public class UpdateAdmissionApplicationValidator : AbstractValidator<UpdateAdmissionApplicationRequest>
{
    public UpdateAdmissionApplicationValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid admission status.");
    }
}
