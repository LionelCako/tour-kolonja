namespace Authentication.API.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(User user);
    }
}
