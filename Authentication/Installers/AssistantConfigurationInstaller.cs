namespace Authentication.Installers
{
    public class AssistantConfigurationInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<AssistantConfiguration>(configuration.GetSection("AssistantConfiguration"));
        }

        public void ConfigureRequestPiplineAsync(WebApplication app)
        {
        }
    }

    public class AssistantConfiguration
    {
        public string Token { get; set; } = string.Empty;
        public string ChatId { get; set; } = string.Empty;
    }
}
