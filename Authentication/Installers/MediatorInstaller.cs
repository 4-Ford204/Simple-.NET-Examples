using System.Reflection;

namespace Authentication.Installers
{
    public class MediatorInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddMediatR(options => options.RegisterServicesFromAssembly(Assembly.GetAssembly(typeof(Program))!));
        }

        public void ConfigureRequestPiplineAsync(WebApplication app)
        {
        }
    }
}
