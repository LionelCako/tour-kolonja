using Content.API.Models;
using Marten.Schema;

namespace Content.API.Data
{
    public class ContentInitialData() : IInitialData
    {
        public async Task Populate(IDocumentStore store, CancellationToken cancellation)
        {
            using var session = store.LightweightSession();

            if (await session.Query<ContentMain>().AnyAsync())
            {
                return;
            }

            session.Store<ContentMain>(PreconfiguredContents());
            await session.SaveChangesAsync();
        }

        private static IEnumerable<ContentMain> PreconfiguredContents()
        {
            // configure Initial data.

            return new List<ContentMain>();
        }
    }
}