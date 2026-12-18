using Authentication.Repositories.Interfaces;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Application.Queries
{
    public record GetRefreshTokenQuery : IRequest<string?>
    {
        [Required]
        public required string Name { get; set; }
        [Required]
        public required string Token { get; set; }
    }

    public class GetRefreshTokenQueryHandler : IRequestHandler<GetRefreshTokenQuery, string?>
    {
        private readonly ILogger<GetRefreshTokenQueryHandler> _logger;
        private readonly ICache _cache;

        public GetRefreshTokenQueryHandler(ILogger<GetRefreshTokenQueryHandler> logger, ICache cache)
        {
            _logger = logger;
            _cache = cache;
        }

        public async Task<string?> Handle(GetRefreshTokenQuery request, CancellationToken cancellationToken)
            => await _cache.GetAsync<string>($"RefreshToken:{request.Name}", cancellationToken);
    }
}
