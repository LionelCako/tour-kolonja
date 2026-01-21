namespace Authentication.API.DTO
{
    public class UserDTO
    {
        public Guid Id { get; set; } = default!;
        public string Username { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }
        public string Email { get; set; } = default!;
        public string Token { get; set; } = default!;
    }
}
