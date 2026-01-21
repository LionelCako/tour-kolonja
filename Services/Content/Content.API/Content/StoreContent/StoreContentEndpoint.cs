
using Microsoft.Extensions.Configuration.CommandLine;
using System.Text.Json;

namespace Content.API.Content.StoreContent
{
    public class ContentChild
    {
        public string? ChildSpecifier { get; set; }
        public string? ChildHeader { get; set; }
        public string? ChildSubheader { get; set; }
        public IFormFile? ChildImage { get; set; }
        public string? ChildText { get; set; }
        public string? ChildBackgroundColor { get; set; }
        public string? ChildColor { get; set; }
        public int ChildOrder { get; set; }
    }

    public class ContentChildParent
    {
        public string? ParentHeader { get; set; }
        public string? ParentSubheader { get; set; }
        public string? ParentDescriptionText { get; set; }
        public string? ParentTemplate { get; set; }
        public IFormFile? ParentImage { get; set; }
        public string? ParentBackground { get; set; }
        public string? ParentThemeColor { get; set; }
        public string? ParentBorder { get; set; }
        public string? ParentSpecifier { get; set; }
        public string? ParentShadowBox { get; set; }
        public string? ParentFontFamily { get; set; }
        public int ParentOrder { get; set; }

        public List<ContentChild> ContentChild { get; set; } = new();
    }

    public class StoreContentRequest
    {
        public int Id { get; set; }
        public string? HRef { get; set; }
        public IFormFile? HeroImageUrl { get; set; }
        public string? HeroHeader { get; set; }
        public string? HeroContent { get; set; }
        public string? HeroTextColor { get; set; }
        public string? BackgroundColor { get; set; }
        public string? Quote { get; set; }
        public string? QuoteAuthor { get; set; }

        public List<ContentChildParent> ContentChildParent { get; set; } = new();
    }
    public record StoreContentResponse(int id);

    public class StoreContentEndpoint : ICarterModule
    {
        public StoreContentCommand RequestToCommand(StoreContentRequest request)
        {
            return new StoreContentCommand(
                request.Id,
                request.HRef,
                request.HeroImageUrl,
                request.HeroHeader,
                request.HeroContent,
                request.HeroTextColor,
                request.BackgroundColor,
                request.Quote,
                request.QuoteAuthor,
                request.ContentChildParent.Select(parent => new ContentChildParentCommand(
                    parent.ParentHeader,
                    parent.ParentSubheader,
                    parent.ParentDescriptionText,
                    parent.ParentTemplate,
                    parent.ParentImage,
                    parent.ParentBackground,
                    parent.ParentThemeColor,
                    parent.ParentBorder,
                    parent.ParentSpecifier,
                    parent.ParentShadowBox,
                    parent.ParentFontFamily,
                    parent.ParentOrder,
                    parent.ContentChild.Select(child => new ContentChildCommand(
                        child.ChildSpecifier,
                        child.ChildHeader,
                        child.ChildSubheader,
                        child.ChildImage,
                        child.ChildText,
                        child.ChildBackgroundColor,
                        child.ChildColor,
                        child.ChildOrder
                    )).ToList()
                )).ToList()
            );
        }
        public void AddRoutes(IEndpointRouteBuilder app)
        {

            app.MapPost("/content", async (HttpRequest req, ISender sender) =>
            {
                var form = await req.ReadFormAsync();
                var json = form["json"];
                if (string.IsNullOrWhiteSpace(json))
                {
                    throw new Exception("The format of the request is incorrect");
                }
                var request = JsonSerializer.Deserialize<StoreContentRequest>(json!, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
                });

                // Map files manually
                var heroImageFile = form.Files["heroImageUrl"];
                if (heroImageFile != null)
                {
                    request!.HeroImageUrl = heroImageFile;
                }

                for (int i = 0; i < request!.ContentChildParent.Count; i++)
                {
                    var parentFile = form.Files[$"ContentChildParent[{i}].ParentImage"];
                    if (parentFile != null)
                    {
                        request.ContentChildParent[i].ParentImage = parentFile;
                    }

                    // Children inside each parent
                    for (int j = 0; j < request.ContentChildParent[i].ContentChild.Count; j++)
                    {
                        var childFile = form.Files[$"ContentChildParent[{i}].ContentChild[{j}].ChildImage"];
                        if (childFile != null)
                        {
                            request.ContentChildParent[i].ContentChild[j].ChildImage = childFile;
                        }
                    }
                }

                var command = RequestToCommand(request);
                
                var result = await sender.Send(command);
                var response = new StoreContentResult(result.id);
                return Results.Created($"/content/{response.id}", response);
            }).WithName("StoreContent")
            .Produces<StoreContentResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Store the content")
            .WithDescription("Store the content with the provided details.");
        }
    }
}
