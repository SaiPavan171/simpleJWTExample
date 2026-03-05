using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Interface.IManagers
{
    public interface IUserManager
    {
        Task<AuthResponse> Register(Register register);
        Task<AuthResponse> Login(Login login);
    }
}
