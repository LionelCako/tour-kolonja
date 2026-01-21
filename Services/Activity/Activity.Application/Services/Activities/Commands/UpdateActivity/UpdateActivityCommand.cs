namespace Activity.Application.Services.Activities.Commands.UpdateActivity
{
    public record UpdateActivityCommand(ActivityDTO Activity)
        : ICommand<UpdateActivityResult>;

    public record UpdateActivityResult(bool IsSuccess);

    public class UpdateActivityCommandValidator
        : AbstractValidator<UpdateActivityCommand>
    {
        public UpdateActivityCommandValidator()
        {
            RuleFor(x => x.Activity)
                .NotNull()
                .WithMessage("Activity data must be provided.");
            When(x => x.Activity != null, () =>
            {
                RuleFor(x => x.Activity.Id)
                    .NotEmpty()
                    .WithMessage("Activity ID is required.");
                RuleFor(x => x.Activity.Title)
                    .NotEmpty()
                    .WithMessage("Activity title is required.")
                    .MaximumLength(200)
                    .WithMessage("Activity title must not exceed 200 characters.");
                RuleFor(x => x.Activity.Description)
                    .NotEmpty()
                    .WithMessage("Activity description is required.")
                    .MaximumLength(1000)
                    .WithMessage("Activity description must not exceed 1000 characters.");
                RuleFor(x => x.Activity.Price)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Activity price must be a non-negative value.");
                RuleFor(x => x.Activity.DurationInHours)
                    .GreaterThan(0)
                    .When(x => x.Activity.DurationInHours.HasValue)
                    .WithMessage("Duration in hours must be greater than zero if provided.");
                RuleFor(x => x.Activity.LocationId)
                    .NotEmpty()
                    .WithMessage("Location ID is required.");
                //RuleForEach(x => x.ActivityDTO.Includes)
                //    .SetValidator(new ActivityIncludeDTOValidator());
                //RuleForEach(x => x.ActivityDTO.Necessities)
                //    .SetValidator(new ActivityNecessityDTOValidator());
            });
        }
    }   
}
