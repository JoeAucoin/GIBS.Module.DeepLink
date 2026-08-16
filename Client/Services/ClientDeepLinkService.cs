using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;

namespace GIBS.Module.DeepLink.Services
{

    public class ClientDeepLinkService : ServiceBase, IDeepLinkService
    {
        public ClientDeepLinkService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("DeepLink");

        public async Task<List<Models.DeepLink>> GetDeepLinksAsync(int ModuleId)
        {
            List<Models.DeepLink> DeepLinks = await GetJsonAsync<List<Models.DeepLink>>(CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId), Enumerable.Empty<Models.DeepLink>().ToList());
            return DeepLinks.OrderBy(item => item.Name).ToList();
        }

        public async Task<Models.DeepLink> GetDeepLinkAsync(int DeepLinkId, int ModuleId)
        {
            return await GetJsonAsync<Models.DeepLink>(CreateAuthorizationPolicyUrl($"{Apiurl}/{DeepLinkId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.DeepLink> AddDeepLinkAsync(Models.DeepLink DeepLink)
        {
            return await PostJsonAsync<Models.DeepLink>(CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, DeepLink.ModuleId), DeepLink);
        }

        public async Task<Models.DeepLink> UpdateDeepLinkAsync(Models.DeepLink DeepLink)
        {
            return await PutJsonAsync<Models.DeepLink>(CreateAuthorizationPolicyUrl($"{Apiurl}/{DeepLink.DeepLinkId}", EntityNames.Module, DeepLink.ModuleId), DeepLink);
        }

        public async Task DeleteDeepLinkAsync(int DeepLinkId, int ModuleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/{DeepLinkId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<string> TrackClickAsync(int DeepLinkId, int ModuleId)
        {
            await GetAsync($"{Apiurl}/click/{DeepLinkId}/{ModuleId}");
            return string.Empty;
        }
    }
}
