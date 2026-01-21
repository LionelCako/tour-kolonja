namespace Content.API.Models
{
    public class ContentChildParent
    {
        public string? ParentHeader { get; set; }
        public string? ParentSubheader { get; set; }
        public string? ParentDescriptionText { get; set; }
        public string ParentTemplate { get; set; } = string.Empty;
        public string? ParentBackground { get; set; }
        public string? ParentImage { get; set; }
        public string? ParentImagePublicId { get; set; }
        public string? ParentThemeColor { get; set; }
        public string? ParentBorder { get; set; }
        public string? ParentShadowBox { get; set; }
        public string? ParentSpecifier { get; set; }
        public string? ParentFontFamily { get; set; }
        public int? ParentOrder { get; set; }
        public List<ContentChild> ContentChild { get; set; } = new();
    }
}
