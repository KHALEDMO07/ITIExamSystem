using ITIExamSystem.Contracts;
using ITIExamSystem.Data.ApplicationDbContext;
using ITIExamSystem.Errors;
using ITIExamSystem.Helpers;
using MapsterMapper;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ITIExamSystem.Services
{
    public class AuthService(ApplicationDbContext db , IMapper mapper): IAuthService
    {
        private readonly ApplicationDbContext _db = db;
        private readonly IMapper _mapper = mapper;

        public async Task<Result<LoginResponse>>LoginAsync(LoginRequest request)
        {
            var user = _db.Users
                .FirstOrDefault(x=> x.Username == request.Username && x.Password == request.Password);

            if (user == null)
                return Result.Failure<LoginResponse>(UserErrors.InvalidCredentials);
            var generateToken = new GenerateToken
            {
                Id = user.Id,
                Username = user.Username,
                Role = user.Role
            };
            string token = GenerateJwtToken(generateToken); 

            var response = _mapper.Map<LoginResponse>(user);
            response.Token = token;
            return Result.Success(response);
        }
        private string GenerateJwtToken(GenerateToken _generateToken)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier , _generateToken.Id.ToString()),
            new Claim(ClaimTypes.Role, _generateToken.Role),
            new Claim(ClaimTypes.Email , _generateToken.Username)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("CfspkjLSk+1ZzRzxmobVsmCyPVn1F6hQB64NUhmY7p0="));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "yourdomain.com",
                audience: "yourdomain.com",
                claims: claims,
                expires: DateTime.Now.AddYears(1),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
