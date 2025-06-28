using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AlibabaClone.WebAPI.Authentication
{
    public class JWTGenerator : IJWTGenerator
    {
        #region [ - Ctor - ]
        public JWTGenerator(IOptions<JWTSettings> jWTSettings)
        {
            _jWTSettings = jWTSettings.Value;
        }
        #endregion

        #region [ - Prop - ]
        private readonly JWTSettings _jWTSettings;
        #endregion

        #region [ - Method - ]

        #region [ - GenerateToken(AuthenticationResponseDTO authenticationResponseDTO) - ]
        public string GenerateToken(AuthenticationResponseDTO authenticationResponseDTO)
        {
            List<Claim> claims = new List<Claim>()
            {
                new Claim(JwtRegisteredClaimNames.Sub, authenticationResponseDTO.Id.ToString()),
                new Claim("phone", authenticationResponseDTO.PhoneNumber)
            };

            authenticationResponseDTO.Roles.ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jWTSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jWTSettings.Issuer,
                audience: _jWTSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jWTSettings.ExpiryMinutes),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        #endregion

        #endregion
    }
}
