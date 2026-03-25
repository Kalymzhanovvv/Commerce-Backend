using System.Reflection.Metadata.Ecma335;
using CommerceBackend.Contracts.Auth;
using CommerceBackend.Infrastructure;
using CommerceBackend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CommerceBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        public AuthController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest register)
        {
            if (register == null) throw new ArgumentNullException(nameof(register));

            var result = await _authService.Register(register);
            if (!result.Success)
            {
                return BadRequest(result.ErrorMessage);
            }

            return Ok($"Регистрация прошла успешно!");
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest login)
        {
            if (login == null)
            {
                return BadRequest();
            }

            var token = await _authService.Login(login);

            if (!token.Success)
            {
                return BadRequest(token.ErrorMessage);
            }
            
            return Ok(new LoginResponse
            {
                AccessToken = token.Value
            });
            
        }

        [HttpPost("telegram")]
        public async Task<IActionResult> TelegramAuthAsync([FromBody] TelegramAuthRequest telegram)
        {
            if (telegram == null)
            {
                return BadRequest();
            }

            var token = await _authService.CheckTelegramUser(telegram);

            if (!token.Success)
            {
                return BadRequest(token.ErrorMessage);
            }
            
            return Ok(new LoginResponse
            {
                AccessToken = token.Value
            });
        }

    }
}
