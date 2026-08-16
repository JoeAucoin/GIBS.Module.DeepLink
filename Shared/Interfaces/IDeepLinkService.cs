using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.DeepLink.Services
{
    public interface IDeepLinkService 
    {
        Task<List<Models.DeepLink>> GetDeepLinksAsync(int ModuleId);

        Task<Models.DeepLink> GetDeepLinkAsync(int DeepLinkId, int ModuleId);

        Task<Models.DeepLink> AddDeepLinkAsync(Models.DeepLink DeepLink);

        Task<Models.DeepLink> UpdateDeepLinkAsync(Models.DeepLink DeepLink);

        Task DeleteDeepLinkAsync(int DeepLinkId, int ModuleId);

        Task<string> TrackClickAsync(int DeepLinkId, int ModuleId);
    }
}
