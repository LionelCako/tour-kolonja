
using Content.API.Models;
using Content.API.Services;

namespace Content.API.Content.StoreContent
{
    public record ContentChildCommand
    (
        string? ChildSpecifier,
        string? ChildHeader,
        string? ChildSubheader,
        IFormFile? ChildImage,
        string? ChildText,
        string? ChildBackgroundColor,
        string? ChildColor,
        int ChildOrder
    );

    public record ContentChildParentCommand
    (
        string? ParentHeader,
        string? ParentSubheader,
        string? ParentDescriptionText,
        string? ParentTemplate,
        IFormFile? ParentImage,
        string? ParentBackground,
        string? ParentThemeColor,
        string? ParentBorder,
        string? ParentSpecifier,
        string? ParentShadowBox,
        string? ParentFontFamily,
        int ParentOrder,

        List<ContentChildCommand> ContentChild
    );

    public record StoreContentCommand
    (
        int Id,
        string? HRef,
        IFormFile? HeroImageUrl,
        string? HeroHeader,
        string? HeroContent,
        string? HeroTextColor,
        string? BackgroundColor,
        string? Quote,
        string? QuoteAuthor,

        List<ContentChildParentCommand> ContentChildParent
    ) : ICommand<StoreContentResult>;

    public record StoreContentResult(int id);

    public class StoreContentCommandValidator : AbstractValidator<StoreContentCommand>
    {
        public StoreContentCommandValidator()
        {
            //Validation Rules Here
        }
    }

    internal class StoreContentCommandHandler
        (IDocumentSession session, IPhotoService photoService)
        : ICommandHandler<StoreContentCommand, StoreContentResult>
    {
        public async Task<StoreContentResult> Handle(StoreContentCommand command, CancellationToken cancellationToken)
        {
            var content = await PrepareContent(command, photoService);

            var existingContent = await session.LoadAsync<ContentMain>(command.Id, cancellationToken);
            if(existingContent != null) {
                await DeleteExistingCloudinaryPhotos(existingContent);
            }

            content.Id = command.Id;

            session.Store<ContentMain>(content);

            await session.SaveChangesAsync(cancellationToken);

            return new StoreContentResult(content.Id);
        }

        internal async Task DeleteExistingCloudinaryPhotos(ContentMain existingContent)
        {
            await photoService.DeletePhotoAsync(existingContent.HeroImagePublicId);
            foreach (var parent in existingContent.ContentChildParent)
            {
                if (parent.ParentImagePublicId != null)
                {
                    await photoService.DeletePhotoAsync(parent.ParentImagePublicId);
                }
                foreach (var child in parent.ContentChild)
                {
                    if (child.ChildImagePublicId != null)
                    {
                        await photoService.DeletePhotoAsync(child.ChildImagePublicId);
                    }
                }
            }
        }

        internal async Task<ContentMain> PrepareContent(StoreContentCommand command, IPhotoService photoService)
        {
            var contentToSave = new ContentMain();

            if (command == null) throw new ArgumentNullException(nameof(command));
            contentToSave.Id = command.Id!;
            contentToSave.HRef = command.HRef!;
            contentToSave.HeroHeader = command.HeroHeader!;
            contentToSave.HeroText = command.HeroContent!;
            contentToSave.HeroTextColor = command.HeroTextColor;
            contentToSave.BackgroundColor = command.BackgroundColor;
            contentToSave.Quote = command.Quote;
            contentToSave.QuoteAuthor = command.QuoteAuthor;
            if (command.HeroImageUrl != null)
            {
                var result = await photoService.UploadPhotoAsync(command.HeroImageUrl);

                if (result.Error != null)
                    throw new Exception(result.Error.Message);

                contentToSave.HeroImageUrl = result.SecureUrl.AbsoluteUri;
                contentToSave.HeroImagePublicId = result.PublicId;
            }

            foreach (var parent in command.ContentChildParent)
            {
                var contentChildParent = new Models.ContentChildParent();
                contentChildParent.ParentHeader = parent.ParentHeader;
                contentChildParent.ParentSubheader = parent.ParentSubheader;
                contentChildParent.ParentDescriptionText = parent.ParentDescriptionText;
                contentChildParent.ParentTemplate = parent.ParentTemplate!;
                contentChildParent.ParentBackground = parent.ParentBackground;
                contentChildParent.ParentThemeColor = parent.ParentThemeColor;
                contentChildParent.ParentBorder = parent.ParentBorder;
                contentChildParent.ParentSpecifier = parent.ParentSpecifier;
                contentChildParent.ParentShadowBox = parent.ParentShadowBox;
                contentChildParent.ParentFontFamily = parent.ParentFontFamily;
                contentChildParent.ParentOrder = parent.ParentOrder;

                if (parent.ParentImage != null)
                {
                    var parentImageResult = await photoService.UploadPhotoAsync(parent.ParentImage);
                    if (parentImageResult.Error != null)
                        throw new Exception(parentImageResult.Error.Message);
                    contentChildParent.ParentImage = parentImageResult.SecureUrl.AbsoluteUri;
                    contentChildParent.ParentImagePublicId = parentImageResult.PublicId;
                }
                foreach (var child in parent.ContentChild)
                {
                    var contentChild = new Models.ContentChild();
                    contentChild.ChildSpecifier = child.ChildSpecifier;
                    contentChild.ChildHeader = child.ChildHeader;
                    contentChild.ChildSubheader = child.ChildSubheader;
                    contentChild.ChildText = child.ChildText;
                    contentChild.ChildBackgroundColor = child.ChildBackgroundColor;
                    contentChild.ChildColor = child.ChildColor;
                    contentChild.ChildOrder = child.ChildOrder;

                    if (child.ChildImage != null)
                    {
                        var childImageResult = await photoService.UploadPhotoAsync(child.ChildImage);
                        if (childImageResult.Error != null)
                            throw new Exception(childImageResult.Error.Message);
                        contentChild.ChildImage = childImageResult.SecureUrl.AbsoluteUri;
                        contentChild.ChildImagePublicId = childImageResult.PublicId;
                    }
                    contentChildParent.ContentChild.Add(contentChild);
                }
                contentToSave.ContentChildParent.Add(contentChildParent);
            }

            return contentToSave;

        }

    }
}