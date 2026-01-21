
using Content.API.Models;
using Content.API.Models.Exceptions;

namespace Content.API.Content.DeleteContent
{
    public record DeleteContentCommand(int Id) : ICommand<DeleteContentResult>;
    public record DeleteContentResult(bool Success);

    public class DeleteContentCommandValidator : AbstractValidator<DeleteContentCommand>
    {
        public DeleteContentCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Content ID is required.");
        }
    }

    public class DeleteContentHandler(IDocumentSession session)
        : ICommandHandler<DeleteContentCommand, DeleteContentResult>
    {
        public async Task<DeleteContentResult> Handle(DeleteContentCommand command, CancellationToken cancellationToken)
        {
            var content = await session.LoadAsync<ContentMain>(command.Id, cancellationToken);

            if (content == null)
            {
                throw new ContentNotFoundException(command.Id);
            }

            session.Delete(content);

            await session.SaveChangesAsync(cancellationToken);

            return new DeleteContentResult(true);
        }
    }
}
