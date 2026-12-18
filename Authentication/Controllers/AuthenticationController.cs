using Authentication.Application.Commands;
using Authentication.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("authentication/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly ILogger<AuthenticationController> _logger;
        private readonly IMediator _mediator;

        public AuthenticationController(ILogger<AuthenticationController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [HttpPost("GenerateToken")]
        public async Task<IActionResult> GenerateToken([FromBody] GenerateTokenCommand request, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!request.Name.Equals(Environment.GetEnvironmentVariable("DEFAULT_NAME") ?? "") ||
                !request.Password.Equals(Environment.GetEnvironmentVariable("DEFAULT_PASSWORD") ?? ""))
            {
                return Unauthorized();
            }

            try
            {
                return Ok(await _mediator.Send(request, cancellationToken));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost("RegenerateToken")]
        public async Task<IActionResult> RegenerateToken([FromBody] GetRefreshTokenQuery request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var token = await _mediator.Send(request, cancellationToken);

                if (token == null)
                {
                    return Unauthorized();
                }

                var tokenBytes = Encoding.UTF8.GetBytes(token);
                var requestTokenBytes = Encoding.UTF8.GetBytes(request.Token);

                if (tokenBytes.Length != requestTokenBytes.Length ||
                    !CryptographicOperations.FixedTimeEquals(tokenBytes, requestTokenBytes))
                {
                    return Unauthorized();
                }

                return Ok(await _mediator.Send(new GenerateTokenCommand()
                {
                    Name = request.Name,
                    Password = request.Token
                }, cancellationToken));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
