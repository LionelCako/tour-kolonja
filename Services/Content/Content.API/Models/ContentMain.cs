namespace Content.API.Models
{
    public class ContentMain
    {
        public int Id { get; set; }
        public string HRef { get; set; } = string.Empty;
        public string HeroImageUrl { get; set; } = string.Empty;
        public string HeroImagePublicId { get; set; } = string.Empty;
        public string HeroHeader { get; set; } = string.Empty;
        public string HeroText { get; set; } = string.Empty;
        public string? HeroTextColor { get; set; }
        public string? BackgroundColor { get; set; }
        public string? Quote { get; set; }
        public string? QuoteAuthor { get; set; }
        public List<ContentChildParent> ContentChildParent { get; set; } = new();
    }
}
