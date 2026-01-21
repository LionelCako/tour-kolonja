using Content.API.Models;
using Content.API.Models.Exceptions;

namespace Content.API.Content.GetContentById
{
    public record GetContentByIdQuery(int id): IQuery<GetContentByIdResult>;
    public record GetContentByIdResult(ContentMain content);

    public class GetContentByIdQueryHandler(IDocumentSession session)
        : IQueryHandler<GetContentByIdQuery, GetContentByIdResult>
    {
        public async Task<GetContentByIdResult> Handle(GetContentByIdQuery request, CancellationToken cancellationToken)
        {
            var contentToReturn = await session.LoadAsync<ContentMain>(request.id,cancellationToken);

            if(contentToReturn == null)
            {
                throw new ContentNotFoundException(request.id);
            }

            return new GetContentByIdResult(contentToReturn);
        }
    }
}
