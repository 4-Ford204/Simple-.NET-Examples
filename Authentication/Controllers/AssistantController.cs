using Authentication.Application.Commands;
using Authentication.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Authentication.Controllers
{
    [Authorize]
    [ApiController]
    [Route("authentication/[controller]")]
    public class AssistantController : ControllerBase
    {
        private readonly ILogger<AssistantController> _logger;
        private readonly IMediator _mediator;

        public AssistantController(ILogger<AssistantController> logger, IMediator mediator)
        {
            _logger = logger;
            _mediator = mediator;
        }

        [AllowAnonymous]
        [HttpGet("GetNotifications")]
        public async Task<IActionResult> GetNotifications(CancellationToken cancellationToken = default)
        {
            try
            {
                var request = new GetUsersQuery();
                var users = await _mediator.Send(request, cancellationToken);
                var notifications = new List<string>();

                foreach (var user in users)
                {
                    if (user.Birthday.Day == DateTime.Today.Day && user.Birthday.Month == DateTime.Today.Month)
                    {
                        var notification = $"Happy Birthday to {user.Name}";
                        await _mediator.Send(new SendMessageCommand() { Message = notification });
                        notifications.Add(notification);
                    }
                }

                return Ok(notifications);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageCommand request, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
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
    }
}
