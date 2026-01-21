
namespace Transportation.API.Transportation.Driver.DeleteDriver
{
    public record DeleteDriverCommand(Guid Id) : ICommand<DeleteDriverResult>;
    public record DeleteDriverResult(bool Success);
    public class DeleteDriverCommandHandler(IDriverRepository repository) 
        : ICommandHandler<DeleteDriverCommand, DeleteDriverResult>
    {
        public async Task<DeleteDriverResult> Handle(DeleteDriverCommand command, CancellationToken cancellationToken)
        {
            await repository.DeleteDriverAsync(command.Id, cancellationToken);
            
            return new DeleteDriverResult(true);
        }
    }
}
