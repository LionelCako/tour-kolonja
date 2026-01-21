using Authentication.API.Data;
using Authentication.API.DTO;
using Authentication.API.Extensions;
using Authentication.API.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace Authentication.API.Controllers
{
    public class AccountController(ApplicationDbContext context, ITokenService tokenService, IPhotoService photoService) 
        : BaseApiController
    {
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult<UserDTO>> Register([FromForm] RegisterDTO registerDTO)
        {
            if(await EmailExists(registerDTO.Email))
            {
                return BadRequest("Email is already in use");
            }
            using var hmac = new HMACSHA512();

            var user = new User
            {
                Username = registerDTO.Username,
                Email = registerDTO.Email,
                PasswordHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(registerDTO.Password)),
                PasswordSalt = hmac.Key
            };

            if (registerDTO.formFile != null)
            {
                var uploadedUser = await user.UploadPhotoAsync(registerDTO.formFile, photoService);
            }

            context.Users.Add(user);
            await context.SaveChangesAsync();

            return user.ToDTO(tokenService);
        }

        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO loginDTO)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Email.ToLower() == loginDTO.Email.ToLower());
            if(user == null)
            {
                return Unauthorized("Invalid email");
            }

            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(loginDTO.Password));
            for(int i = 0; i < computedHash.Length; i++)
            {
                if(computedHash[i] != user.PasswordHash[i])
                {
                    return Unauthorized("Invalid password");
                }
            }

            return user.ToDTO(tokenService);
        }

        private async Task<bool> EmailExists(string email)
        {
            return await context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
        }


        [HttpPost]
        [Route("add-photo")]
        public async Task<ActionResult<UserDTO>> AddPhoto([FromForm] IFormFile formFile)
        {
            var user = await context.Users.FirstOrDefaultAsync(x => x.Id == Guid.Parse("4e5a15ca-88b9-4aa5-b65f-08ddf8298491"));

            if (user == null)
                return BadRequest("User could not be updated!");

            await user.UploadPhotoAsync(formFile, photoService);

            context.Update(user);
            await context.SaveChangesAsync();
            return user.ToDTO(tokenService);
        }
    }
}
