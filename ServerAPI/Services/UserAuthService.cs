using Microsoft.IdentityModel.Tokens;
using ServerAPI.View;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ServerAPI.Services
{
    public class UserAuthService
    {
        public string Generate(User user)
        {

            var handler = new JwtSecurityTokenHandler();

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Utils.JWT.Key),
                SecurityAlgorithms.HmacSha256Signature);


            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = GenerateClaims(user),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = credentials,
            };
            var token = handler.CreateToken(tokenDescriptor);
            return handler.WriteToken(token);
        }
        private ClaimsIdentity GenerateClaims(User user)
        {
            var ci = new ClaimsIdentity();
            ci.AddClaim(new Claim(ClaimTypes.Name, user.Value));

            return ci;
        }
    }
}
