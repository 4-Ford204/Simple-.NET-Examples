using Authentication.Extensions;
using Authentication.Models;
using MediatR;
using System.Globalization;
using System.Text.Json;

namespace Authentication.Application.Queries
{
    public record GetUsersQuery : IRequest<List<User>>
    {
    }

    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, List<User>>
    {
        private readonly ILogger<GetUsersQueryHandler> _logger;

        public GetUsersQueryHandler(ILogger<GetUsersQueryHandler> logger)
        {
            _logger = logger;
        }

        public async Task<List<User>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            var users = new List<User>();
            var text = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "DatabaseContext", "user.json"), cancellationToken);
            var options = new JsonDocumentOptions
            {
                CommentHandling = JsonCommentHandling.Skip
            };

            using var document = JsonDocument.Parse(text, options);

            foreach (var user in document.RootElement.EnumerateArray())
            {

                users.Add(new User
                {
                    Name = user.GetProperty("name").Parse<string>()!,
                    Birthday = DateTime.ParseExact(user.GetProperty("birthday").Parse<string>()!, "dd/MM/yyyy", CultureInfo.InvariantCulture)
                });
            }

            return users;
        }
    }
}
