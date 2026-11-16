using FluentValidation;
using SMS.Application.DTOs.Academic;

namespace SMS.Application.Validators.Academic;

public class CreateGradeLevelValidator : AbstractValidator<CreateGradeLevelRequest>
{
    public CreateGradeLevelValidator()
    {
        RuleFor(x => x.GradeStageId)
            .NotEmpty().WithMessage("Grade stage is required.");
        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required.")
            .MaximumLength(100);
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("English name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LevelNumber)
            .InclusiveBetween(1, 12).WithMessage("Level number must be between 1 and 12.");
    }
}

public class UpdateGradeLevelValidator : AbstractValidator<UpdateGradeLevelRequest>
{
    public UpdateGradeLevelValidator()
    {
        RuleFor(x => x.NameAr)
            .NotEmpty().WithMessage("Arabic name is required.")
            .MaximumLength(100);
        RuleFor(x => x.NameEn)
            .NotEmpty().WithMessage("English name is required.")
            .MaximumLength(100);
        RuleFor(x => x.LevelNumber)
            .InclusiveBetween(1, 12).WithMessage("Level number must be between 1 and 12.");
    }
}
