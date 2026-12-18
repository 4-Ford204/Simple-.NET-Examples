using Authentication.Repositories.Interfaces;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Authentication.Application.Commands
{
    public record GenerateTokenCommand : IRequest<object>
    {
        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Password { get; set; }
    }

    public class GenerateTokenCommandHandler : IRequestHandler<GenerateTokenCommand, object>
    {
        private readonly ILogger<GenerateTokenCommandHandler> _logger;
        private readonly IConfiguration _configuration;
        private readonly ICache _cache;

        public GenerateTokenCommandHandler(
            ILogger<GenerateTokenCommandHandler> logger,
            IConfiguration configuration,
            ICache cache)
        {
            _logger = logger;
            _configuration = configuration;
            _cache = cache;
        }

        public async Task<object> Handle(GenerateTokenCommand request, CancellationToken cancellationToken)
        {
            var time = DateTime.UtcNow;
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Name, request.Name),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, time.ToUniversalTime().ToString(), ClaimValueTypes.Integer64)
                ]),
                NotBefore = time,
                Expires = time.Add(TimeSpan.FromSeconds(int.Parse(_configuration["JWTConfiguration:Expires"] ?? "300"))),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWTConfiguration:Key"] ?? "")), SecurityAlgorithms.HmacSha256)
            };
            var accessToken = tokenHandler.CreateToken(tokenDescriptor);
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            await _cache.SetAsync($"RefreshToken:{request.Name}", refreshToken, TimeSpan.FromDays(7), cancellationToken);

            return new
            {
                AccessToken = tokenHandler.WriteToken(accessToken),
                RefreshToken = refreshToken,
                Expiration = tokenDescriptor.Expires
            };
        }
    }
}
