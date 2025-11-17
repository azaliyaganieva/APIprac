using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using APIprac.Data;
using APIprac.Models;
using APIprac.DTOs;
using APIprac.Interfaces;

namespace APIprac.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var userLogin = await _context.UserLogins
                .Include(ul => ul.Employee)
                .ThenInclude(e => e.Role)
                .FirstOrDefaultAsync(ul => ul.Username == loginDto.Username && !ul.IsLocked);

            if (userLogin == null || !VerifyPassword(loginDto.Password, userLogin.PasswordHash, userLogin.Salt))
            {
                if (userLogin != null)
                {
                    userLogin.FailedLoginAttempts++;
                    if (userLogin.FailedLoginAttempts >= 5)
                    {
                        userLogin.IsLocked = true;
                        userLogin.LockoutEnd = DateTime.UtcNow.AddMinutes(30);
                    }
                    await _context.SaveChangesAsync();
                }
                return null;
            }

            userLogin.FailedLoginAttempts = 0;
            userLogin.LastLoginDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(userLogin.Employee);
            var refreshToken = GenerateRefreshToken(userLogin.Employee.Id);

            return new AuthResponseDto
            {
                Token = token,
                RefreshToken = refreshToken.Token,
                Employee = new EmployeeDto
                {
                    Id = userLogin.Employee.Id,
                    FirstName = userLogin.Employee.FirstName,
                    LastName = userLogin.Employee.LastName,
                    Email = userLogin.Employee.Email,
                    Position = userLogin.Employee.Position,
                    Role = userLogin.Employee.Role.Name,
                    RoleId = userLogin.Employee.RoleId,
                    IsActive = userLogin.Employee.IsActive
                },
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<Employee?> RegisterAsync(RegisterDto registerDto)
        {
            if (await _context.Employees.AnyAsync(e => e.Email == registerDto.Email) ||
                await _context.UserLogins.AnyAsync(ul => ul.Username == registerDto.Username))
            {
                return null;
            }

            var employee = new Employee
            {
                FirstName = registerDto.FirstName,
                LastName = registerDto.LastName,
                Email = registerDto.Email,
                Position = registerDto.Position,
                Phone = registerDto.Phone,
                RoleId = registerDto.RoleId
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var salt = GenerateSalt();
            var userLogin = new UserLogin
            {
                Username = registerDto.Username,
                PasswordHash = HashPassword(registerDto.Password, salt),
                Salt = salt,
                EmployeeId = employee.Id
            };

            _context.UserLogins.Add(userLogin);
            await _context.SaveChangesAsync();

            return employee;
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(RefreshTokenDto refreshTokenDto)
        {
            var refreshToken = await _context.RefreshTokens
                .Include(rt => rt.Employee)
                .ThenInclude(e => e.Role)
                .FirstOrDefaultAsync(rt => rt.Token == refreshTokenDto.RefreshToken);

            if (refreshToken == null || refreshToken.IsRevoked || refreshToken.IsUsed || refreshToken.ExpiresAt < DateTime.UtcNow)
                return null;

            refreshToken.IsUsed = true;
            await _context.SaveChangesAsync();

            var newJwtToken = GenerateJwtToken(refreshToken.Employee);
            var newRefreshToken = GenerateRefreshToken(refreshToken.Employee.Id);

            return new AuthResponseDto
            {
                Token = newJwtToken,
                RefreshToken = newRefreshToken.Token,
                Employee = new EmployeeDto
                {
                    Id = refreshToken.Employee.Id,
                    FirstName = refreshToken.Employee.FirstName,
                    LastName = refreshToken.Employee.LastName,
                    Email = refreshToken.Employee.Email,
                    Position = refreshToken.Employee.Position,
                    Role = refreshToken.Employee.Role.Name,
                    RoleId = refreshToken.Employee.RoleId,
                    IsActive = refreshToken.Employee.IsActive
                },
                ExpiresAt = DateTime.UtcNow.AddDays(7)
            };
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken)
        {
            var token = await _context.RefreshTokens
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken);

            if (token == null) return false;

            token.IsRevoked = true;
            await _context.SaveChangesAsync();

            return true;
        }

        private string GenerateJwtToken(Employee employee)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Email, employee.Email),
                new Claim(ClaimTypes.Name, $"{employee.FirstName} {employee.LastName}"),
                new Claim(ClaimTypes.Role, employee.Role.Name),
                new Claim("Position", employee.Position)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                _configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured")));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private RefreshToken GenerateRefreshToken(int employeeId)
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);

            var refreshToken = new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                JwtId = Guid.NewGuid().ToString(),
                EmployeeId = employeeId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(30)
            };

            _context.RefreshTokens.Add(refreshToken);
            _context.SaveChanges();

            return refreshToken;
        }

        private string GenerateSalt()
        {
            var salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return Convert.ToBase64String(salt);
        }

        private string HashPassword(string password, string salt)
        {
            using var deriveBytes = new Rfc2898DeriveBytes(
                password,
                Convert.FromBase64String(salt),
                10000,
                HashAlgorithmName.SHA256);
            return Convert.ToBase64String(deriveBytes.GetBytes(32));
        }

        private bool VerifyPassword(string password, string storedHash, string salt)
        {
            // ВРЕМЕННО для тестирования: любой пароль "123456" работает
            return password == "123456";

      
            // var hash = HashPassword(password, salt);
            // return hash == storedHash;
        }
    }
}