using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskManaging.Api.DTOs.Auth;
using TaskManaging.Api.Identity;
using TaskManaging.Api.Services.Interfaces;

namespace TaskManaging.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJwtService _jwtService;

        public AuthController(UserManager<ApplicationUser> userManager, IJwtService jwtService)
        {
           _userManager = userManager;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO dto)
        {
            var newUser = new ApplicationUser
            {
                Email = dto.Email,
                UserName = dto.Email             
            };
            var userCreation = await _userManager.CreateAsync(newUser, dto.Password);
            if (!userCreation.Succeeded)
            {
                return BadRequest(userCreation.Errors);
            }
            return Ok("User created successfully");
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var loginUser = await _userManager.FindByEmailAsync(dto.Email);
            if(loginUser == null)
            {
                return Unauthorized();
            }
            var checkPassword = await _userManager.CheckPasswordAsync(loginUser, dto.Password);
            if(!checkPassword)
            {
                return Unauthorized();
            }
            var token = _jwtService.GenerateToken(loginUser);

            return Ok(new
            {
                token = token
            });
        }
    }
}
