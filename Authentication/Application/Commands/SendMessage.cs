using Authentication.Installers;
using MediatR;
using Microsoft.Extensions.Options;
using System.ComponentModel.DataAnnotations;

namespace Authentication.Application.Commands
{
    public record SendMessageCommand : IRequest<object>
    {
        [Required]
        public required string Message { get; set; }
    }

    public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, object?>
    {
        private readonly ILogger<SendMessageCommandHandler> _logger;
        private readonly AssistantConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public SendMessageCommandHandler(
            ILogger<SendMessageCommandHandler> logger,
            IOptions<AssistantConfiguration> configuration,
            IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _configuration = configuration.Value;
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://api.telegram.org/");
        }

        public async Task<object?> Handle(SendMessageCommand request, CancellationToken cancellationToken)
        {
            var URL = $"/bot{_configuration.Token}/sendMessage";
            var body = new
            {
                chat_id = _configuration.ChatId,
                text = request.Message
            };
            var response = await _httpClient.PostAsJsonAsync(URL, body, cancellationToken);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<object?>(cancellationToken);
        }
    }
}
