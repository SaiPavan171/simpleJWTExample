using simpleJWTExample.DataAccess.Entities;
using simpleJWTExample.Interface.IManagers;
using simpleJWTExample.Interface.Services;
using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Services
{
    public class UserService:IUserService
    {
        protected readonly IUserManager _manager;
        public UserService(IUserManager manager)
        {
            _manager = manager;
        }
        public async Task<AuthResponse> Register(Register register)
        {
           return await _manager.Register(register);

        }
        public async Task<AuthResponse> Login(Login login)
        {
            return await _manager.Login(login);
        }
    }
}
