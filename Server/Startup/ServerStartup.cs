using Microsoft.AspNetCore.Builder; 
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Oqtane.Infrastructure;
using GIBS.Module.Florist.Repository;
using GIBS.Module.Florist.Services;

namespace GIBS.Module.Florist.Startup
{
    public class ServerStartup : IServerStartup
    {
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // not implemented
        }

        public void ConfigureMvc(IMvcBuilder mvcBuilder)
        {
            // not implemented
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddTransient<IFloristService, ServerFloristService>();
            services.AddDbContextFactory<FloristContext>(opt => { }, ServiceLifetime.Transient);
        }
    }
}
