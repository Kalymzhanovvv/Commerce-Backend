using CommerceBackend.Contracts.Auth;
using CommerceBackend.Domain;
using CommerceBackend.Infrastructure;
using CommerceBackend.Infrastructure.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using CommerceBackend.Shared;

namespace CommerceBackend.Services
{
    public class AuthService
    {
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly ApplicationContext _context;
        private readonly PasswordHash _passwordHash;

        public AuthService(ApplicationContext applicationContext, JwtTokenGenerator jwtTokenGenerator,
            PasswordHash passwordHash)
        {
            _context = applicationContext;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHash = passwordHash;
        }


        public async Task<Result> Register(RegisterRequest reqister)
        {
            if (reqister == null)
            {
                return Result.Fail("Форма не заполнена или заполнена некорректно");
            }

            var duplicateUser = _context.Users.FirstOrDefault(u => u.Email == reqister.Email);
            if (duplicateUser != null)
            {
                return Result.Fail("Пользователь с такой почтой уже существует");
            }

            var newUser = new User
            {
                Email = reqister.Email,
                UserName = reqister.Login,
                FirstName = reqister.Name,
                PhoneNumber = reqister.PhoneNumber,
                PasswordHash = _passwordHash.Hash(reqister.Password),
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();
            return Result.Ok();
        }


        public async Task<Result<string>> Login(LoginRequest login)
        {
            bool checkPwd = false;

            if (login is null)
            {
                return Result<string>.Fail("Форма не заполнена или заполнена некорректно");
            }

            var findUser = _context.Users.FirstOrDefault(u => u.Email == login.Email);
            if (findUser == null)
            {
                return Result<string>.Fail("Пользователь с такой почтой не найден");
            }

            var chechPassword = _passwordHash.Verify(findUser.PasswordHash, login.Password);

            if (chechPassword == PasswordVerificationResult.Failed)
            {
                return Result<string>.Fail("Пароль неправильный");
            }

            var stringToken = _jwtTokenGenerator.GenerateToken(findUser.Id);
            return Result<string>.Ok(stringToken);
        }

        public async Task<Result<string>> CheckTelegramUser(TelegramAuthRequest telegram)
        {
            if (telegram is null)
            {
                return Result<string>.Fail();
            }
            
            var findUser = _context.Users.FirstOrDefault(u => u.TelegramId == telegram.TelegramId);
            if (findUser != null)
            {
                return Result<string>.Ok(_jwtTokenGenerator.GenerateToken(findUser.Id));
            }

            User user = new User
            {
                TelegramId = telegram.TelegramId,
                UserName = telegram.UserName
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Result<string>.Ok(_jwtTokenGenerator.GenerateToken(findUser.Id));
        }
    }
}