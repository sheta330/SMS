using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateGradeStageValidator : AbstractValidator<CreateGradeStageRequest>
{
    public CreateGradeStageValidator()
    {
        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required.")
            .MaximumLength(100);
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("English name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StageCode)
            .NotEmpty().WithMessage("Stage code is required.")
            .MaximumLength(20);
        RuleFor(x => x.Order)
            .InclusiveBetween(1, 10).WithMessage("Order must be between 1 and 10.");
    }
}

public class UpdateGradeStageValidator : AbstractValidator<UpdateGradeStageRequest>
{
    public UpdateGradeStageValidator()
    {
        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required.")
            .MaximumLength(100);
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("English name is required.")
            .MaximumLength(100);
        RuleFor(x => x.StageCode)
            .NotEmpty().WithMessage("Stage code is required.")
            .MaximumLength(20);
        RuleFor(x => x.Order)
            .InclusiveBetween(1, 10).WithMessage("Order must be between 1 and 10.");
    }
}
