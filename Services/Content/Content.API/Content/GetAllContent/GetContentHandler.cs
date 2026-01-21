using Content.API.Models;

namespace Content.API.Content.GetAllContent
{
    public record GetAllContentQuery() : IQuery<GetAllContentResult>;
    public record GetAllContentResult(IReadOnlyList<ContentMain> Content);
    public class GetContentHandler(IDocumentSession session)
        : IQueryHandler<GetAllContentQuery, GetAllContentResult>
    {
        public async Task<GetAllContentResult> Handle(GetAllContentQuery request, CancellationToken cancellationToken)
        {
            var contentToReturn = await session.Query<ContentMain>()
                                          .ToListAsync(cancellationToken);

            return new GetAllContentResult(contentToReturn);
        }
    }
}
