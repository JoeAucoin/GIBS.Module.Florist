using Microsoft.Extensions.DependencyInjection;
using Oqtane.Services;
using GIBS.Module.Florist.Services;

namespace GIBS.Module.Florist.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IFloristService, FloristService>();
        }
    }
}
