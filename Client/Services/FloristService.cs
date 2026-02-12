using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Oqtane.Services;
using Oqtane.Shared;

namespace GIBS.Module.Florist.Services
{
    public class FloristService : ServiceBase, IFloristService
    {
        public FloristService(HttpClient http, SiteState siteState) : base(http, siteState) { }

        private string Apiurl => CreateApiUrl("Florist");

        public async Task<List<Models.Florist>> GetFloristsAsync(int ModuleId)
        {
            List<Models.Florist> Florists = await GetJsonAsync<List<Models.Florist>>(CreateAuthorizationPolicyUrl($"{Apiurl}?moduleid={ModuleId}", EntityNames.Module, ModuleId), Enumerable.Empty<Models.Florist>().ToList());
            return Florists.OrderBy(item => item.Name).ToList();
        }

        public async Task<Models.Florist> GetFloristAsync(int FloristId, int ModuleId)
        {
            return await GetJsonAsync<Models.Florist>(CreateAuthorizationPolicyUrl($"{Apiurl}/{FloristId}/{ModuleId}", EntityNames.Module, ModuleId));
        }

        public async Task<Models.Florist> AddFloristAsync(Models.Florist Florist)
        {
            return await PostJsonAsync<Models.Florist>(CreateAuthorizationPolicyUrl($"{Apiurl}", EntityNames.Module, Florist.ModuleId), Florist);
        }

        public async Task<Models.Florist> UpdateFloristAsync(Models.Florist Florist)
        {
            return await PutJsonAsync<Models.Florist>(CreateAuthorizationPolicyUrl($"{Apiurl}/{Florist.FloristId}", EntityNames.Module, Florist.ModuleId), Florist);
        }

        public async Task DeleteFloristAsync(int FloristId, int ModuleId)
        {
            await DeleteAsync(CreateAuthorizationPolicyUrl($"{Apiurl}/{FloristId}/{ModuleId}", EntityNames.Module, ModuleId));
        }
    }
}
