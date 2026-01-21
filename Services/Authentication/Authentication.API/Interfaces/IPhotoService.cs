using CloudinaryDotNet.Actions;

namespace Authentication.API.Interfaces
{
    public interface IPhotoService 
    {
        Task<ImageUploadResult> UploadPhotoAsync(IFormFile file);
        Task<DeletionResult> DeletePhotoAsync(string publicId);
    }
}
