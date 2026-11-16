using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateAcademicYearValidator : AbstractValidator<CreateAcademicYearRequest>
{
    public CreateAcademicYearValidator()
    {
        RuleFor(x => x.YearName)
            .NotEmpty().WithMessage("Year name is required.")
            .MaximumLength(50).WithMessage("Year name must not exceed 50 characters.");
        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required.")
            .LessThan(x => x.EndDate).WithMessage("Start date must be before end date.");
        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required.");
    }
}

public class UpdateAcademicYearValidator : AbstractValidator<UpdateAcademicYearRequest>
{
    public UpdateAcademicYearValidator()
    {
        RuleFor(x => x.YearName)
            .NotEmpty().WithMessage("Year name is required.")
            .MaximumLength(50);
        RuleFor(x => x.StartDate)
            .NotEmpty()
            .LessThan(x => x.EndDate).WithMessage("Start date must be before end date.");
        RuleFor(x => x.EndDate)
            .NotEmpty();
    }
}
