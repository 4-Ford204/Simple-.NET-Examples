using Authentication.Installers;
using Authentication.Models.Assistant;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Authentication.Controllers
{
    [ApiController]
    [Route("authentication/[controller]")]
    public class AssistantController : ControllerBase
    {
        private readonly ILogger<AssistantController> _logger;
        private readonly AssistantConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public AssistantController(
            ILogger<AssistantController> logger,
            IOptions<AssistantConfiguration> configuration,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _configuration = configuration.Value;
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://api.telegram.org/");
        }

        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDTO sendMessageDTO, CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var URL = $"/bot{_configuration.Token}/sendMessage";
                var body = new
                {
                    chat_id = _configuration.ChatId,
                    text = sendMessageDTO.Message
                };

                var response = await _httpClient.PostAsJsonAsync(URL, body, cancellationToken);

                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadFromJsonAsync<object>(cancellationToken);

                return Ok(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
