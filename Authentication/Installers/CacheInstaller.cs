using Authentication.Repositories.Implementations.Cache;
using Authentication.Repositories.Interfaces;

namespace Authentication.Installers
{
    public class CacheInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();
            services.AddSingleton<ICache, MemoryCache>();
        }
    }
}
