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

namespace CommerceBackend.Services
{
    public class AuthService
    {
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly ApplicationContext _context;
        private readonly PasswordHash _passwordHash;

        public AuthService(ApplicationContext applicationContext, JwtTokenGenerator jwtTokenGenerator, PasswordHash passwordHash)
        {
            _context = applicationContext;
            _jwtTokenGenerator = jwtTokenGenerator;
            _passwordHash = passwordHash;
        }


        public async Task<string> Register(RegisterRequest reqister)
        {
            if(reqister == null)
            {
                return "Форма не заполнена или заполнена некорректно";
            }

            var duplicateUser = _context.Users.FirstOrDefault(u => u.Email == reqister.Email);
            if (duplicateUser != null)
            {
                return "Пользователь с такой почтой уже существует";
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
            return "OK";
        }


        public async Task<string> Login(LoginRequest login)
        {
            bool checkPwd = false;

            if (login is null)
            {
                return "Форма не заполнена или заполнена некорректно";
            }

            var findUser = _context.Users.FirstOrDefault(u => u.Email ==  login.Email);
            if (findUser == null)
            {
                return "Пользователь с такой почтой не найден";
            }

            var chechPassword = _passwordHash.Verify(findUser.PasswordHash, login.Password);

            if (chechPassword == PasswordVerificationResult.Failed)
            {
                return "Not auth";
            }

            var stringToken = _jwtTokenGenerator.GenerateToken(findUser.Id);
            return stringToken;
        }

        public async Task<string> CheckTelegramUser(TelegramAuthRequest telegram)
        {
            var findUser = _context.Users.FirstOrDefault(u => u.TelegramId == telegram.TelegramId);
            if (findUser != null)
            {
                return _jwtTokenGenerator.GenerateToken(findUser.Id);
            }

            User user = new User
            {
                TelegramId = telegram.TelegramId,
                UserName = telegram.UserName
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return _jwtTokenGenerator.GenerateToken(user.Id);

            
        }
    }
}
