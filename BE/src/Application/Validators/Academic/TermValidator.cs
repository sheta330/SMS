using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateTermValidator : AbstractValidator<CreateTermRequest>
{
    public CreateTermValidator()
    {
        RuleFor(x => x.AcademicYearId)
            .NotEmpty().WithMessage("Academic year is required.");
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Term name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .LessThan(x => x.EndDate).WithMessage("Start date must be before end date.");
        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");
    }
}

public class UpdateTermValidator : AbstractValidator<UpdateTermRequest>
{
    public UpdateTermValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Term name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .LessThan(x => x.EndDate).WithMessage("Start date must be before end date.");
        RuleFor(x => x.EndDate)
            .NotEmpty();
    }
}
