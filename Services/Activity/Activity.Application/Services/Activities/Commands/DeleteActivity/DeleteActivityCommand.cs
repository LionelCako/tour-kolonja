namespace Activity.Application.Services.Activities.Commands.DeleteActivity
{
    public record DeleteActivityCommand(Guid Id) : ICommand<DeleteActivityResult>;
    
    public record DeleteActivityResult(bool IsSuccess);

    public class DeleteActivityCommandValidator : AbstractValidator<DeleteActivityCommand>
    {
        public DeleteActivityCommandValidator()
        {
            RuleFor(command => command.Id).NotNull().WithMessage("Id cannot be null");
        }
    }
}
