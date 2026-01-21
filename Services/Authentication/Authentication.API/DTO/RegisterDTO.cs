using System.ComponentModel.DataAnnotations;

namespace Authentication.API.DTO
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Username is Required")]
        public string Username { get; set; } = default!;
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Email must have standard form")]
        public string Email { get; set; } = default!;
        public string Password { get; set; } = default!;
        public IFormFile? formFile { get; set; }
    }
}
