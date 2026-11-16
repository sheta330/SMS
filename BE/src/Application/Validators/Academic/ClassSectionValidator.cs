using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateClassSectionValidator : AbstractValidator<CreateClassSectionRequest>
{
    public CreateClassSectionValidator()
    {
        RuleFor(x => x.GradeLevelId)
            .NotEmpty().WithMessage("Grade level is required.");
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Academic year is required.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required.")
            .MaximumLength(50);
        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0.");
    }
}

public class UpdateClassSectionValidator : AbstractValidator<UpdateClassSectionRequest>
{
    public UpdateClassSectionValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Class name is required.")
            .MaximumLength(50);
        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0.");
    }
}
