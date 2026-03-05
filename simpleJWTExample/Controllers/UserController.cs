using Microsoft.AspNetCore.Mvc;
using simpleJWTExample.Interface.Services;
using simpleJWTExample.Models.DTOs;

namespace simpleJWTExample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        protected readonly IUserService _service;
        public UserController(IUserService service)
        {
            _service = service;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] Register register)
        {
            try
            {
                var response = await _service.Register(register);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(Login login)
        {
            try
            {
                var response = await _service.Login(login);
                if (response == null) { return Unauthorized(new { message = "Invalid Credentials" }); }
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
