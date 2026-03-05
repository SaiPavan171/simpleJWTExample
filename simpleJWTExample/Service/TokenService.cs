using Microsoft.IdentityModel.Tokens;
using simpleJWTExample.Interface.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace simpleJWTExample.Service
{
    public class TokenService : ITokenService
    {
        protected readonly IConfiguration _configuration;
        public TokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string TokenGenerator(string UserName, string Role)
        {
            //reading values from appsettings.json
            var Key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            //creating symmetric key using secret Key
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Key));

            //defining credentials using the symmetric key and algorithm
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            //adding claims contains user data 
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, UserName),
                new Claim(ClaimTypes.Role,Role)
            };
            //creating actual token here 

            var token = new JwtSecurityToken
            (
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials
            );

            //converting the token into string 
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
