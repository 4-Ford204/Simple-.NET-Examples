using Authentication.Application.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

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

        [HttpPost("GenerateJWTToken")]
        public async Task<IActionResult> GenerateJWTToken([FromBody] GenerateTokenCommand request)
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
                return Ok(await _mediator.Send(request));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
