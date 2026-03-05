using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Interface.Services
{
    public interface IUserService
    {
        Task<AuthResponse> Register(Register register);
        Task<AuthResponse> Login(Login login);
    }
}
