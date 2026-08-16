using Microsoft.Extensions.DependencyInjection;
using System.Linq;
using Oqtane.Services;
using GIBS.Module.DeepLink.Services;

namespace GIBS.Module.DeepLink.Startup
{
    public class ClientStartup : IClientStartup
    {
        public void ConfigureServices(IServiceCollection services)
        {
            if (!services.Any(s => s.ServiceType == typeof(IDeepLinkService)))
            {
                services.AddScoped<IDeepLinkService, ClientDeepLinkService>();
            }

            if (!services.Any(s => s.ServiceType == typeof(ICategoryService)))
            {
                services.AddScoped<ICategoryService, ClientCategoryService>();
            }
        }
    }
}
