using Authentication.API.DTO;
using Authentication.API.Interfaces;

namespace Authentication.API.Extensions
{
    public static class UserExtensions
    {
        public static UserDTO ToDTO(this User user, ITokenService tokenService)
        {
            return new UserDTO()
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                ImageUrl = user.ImageUrl,
                ImagePublicId = user.ImagePublicId,
                Token = tokenService.CreateToken(user)
            };
        }

        public static async Task<User> UploadPhotoAsync(this User user, IFormFile formFile, IPhotoService photoService)
        {
            var result = await photoService.UploadPhotoAsync(formFile);

            if (result.Error != null)
                throw new Exception(result.Error.Message);

            user.ImageUrl = result.SecureUrl.AbsoluteUri;
            user.ImagePublicId = result.PublicId;

            return user;
        }
    }
}
