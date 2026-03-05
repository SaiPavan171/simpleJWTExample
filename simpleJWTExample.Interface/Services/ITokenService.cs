namespace simpleJWTExample.Interface.Services
{
    public interface ITokenService
    {
        string TokenGenerator(string UserName, string Role);
    }
}
