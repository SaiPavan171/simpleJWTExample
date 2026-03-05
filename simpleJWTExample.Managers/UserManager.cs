using AutoMapper;
using BCrypt.Net;
using simpleJWTExample.DataAccess.Entities;
using simpleJWTExample.Interface.IManagers;
using simpleJWTExample.Interface.IRepositries;
using simpleJWTExample.Interface.Services;
using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Managers
{
    public class UserManager:IUserManager
    {
        protected readonly IMapper _mapper;
        protected readonly IGenericRepository<User> _repository;
        protected readonly ITokenService _tokenService;
        public UserManager(IMapper mapper, IGenericRepository<User> repository, ITokenService tokenService)
        {
            _mapper = mapper;
            _repository = repository;
            _tokenService = tokenService;
        }
        public async Task<AuthResponse> Register(Register register)
        {
            var exusers = await _repository.FindAsync(a => a.UserName == register.UserName);
            var exuser = exusers.FirstOrDefault();
            if (exuser != null) { throw new InvalidOperationException("User Already Presented!"); }
            var user = _mapper.Map<User>(register);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(register.Password);
            await _repository.AddUserAsync(user);
            await _repository.SaveChangesAsync();
            var token = _tokenService.TokenGenerator(register.UserName, register.Role);
            return new AuthResponse { Token = token, UserName = register.UserName, Role = register.Role };

        }
        public async Task<AuthResponse> Login(Login login)
        {
            var users = await _repository.FindAsync(a=>a.UserName == login.UserName) ;
            var user = users.FirstOrDefault();
            if (user==null || !BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash)) { return null; }
            var token =_tokenService.TokenGenerator(user.UserName, user.Role);
            return new AuthResponse { Token = token,UserName = user.UserName, Role = user.Role };   
        }

    }
}
