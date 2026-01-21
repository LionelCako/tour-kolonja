using Authentication.API.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;

namespace Authentication.API.Services
{
    public class TokenService(IConfiguration configuration) : ITokenService
    {
        public string CreateToken(User user)
        {
            var tokenKey = configuration["TokenKey"] ?? throw new Exception("The Token Key is missing");
            if (tokenKey.Length < 64)
            {
                throw new Exception("The TokenKey must be at least 64 characters long.");
            }
            var securityKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(tokenKey));

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, "Role"),
                new Claim("ProfilePic", user.ImageUrl ?? ""),
                new Claim("Company", "Company")
            };

            var cred = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = cred
            };

            var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();

            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
