using BusinessLogic.Interface;
using DataAccess.Interface;
using DTO.Authentication;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BusinessLogic.Service {
    public class LoginService : ILoginService {

        // Secret KEY
        // TODO: move to appsettings in prod
        private const string JwtKey = "this_is_a_super_secret_key_12345678"; // 32+ chars

        private readonly IUserRepository _userRepository;

        public LoginService(IUserRepository userRepository) {
            _userRepository = userRepository;
        }
        public DTOLoginResponse Authenticate(DTOLoginRequest request) {

            if (request == null || string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password)) {
                return null!;
            }

            var user = _userRepository.GetUser(request.Username, request.Password);
            if (user == null) {
                return null!;
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(JwtKey);

            var tokenDescriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)

                }),
                Expires = DateTime.UtcNow.AddHours(12),
                Issuer = "OneViewAPI",
                Audience = "OneViewClient",
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return new DTOLoginResponse { Token = tokenHandler.WriteToken(token) };
        }
    }
}