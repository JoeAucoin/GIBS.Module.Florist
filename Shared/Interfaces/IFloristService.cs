using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.Florist.Services
{
    public interface IFloristService 
    {
        Task<List<Models.Florist>> GetFloristsAsync(int ModuleId);

        Task<Models.Florist> GetFloristAsync(int FloristId, int ModuleId);

        Task<Models.Florist> AddFloristAsync(Models.Florist Florist);

        Task<Models.Florist> UpdateFloristAsync(Models.Florist Florist);

        Task DeleteFloristAsync(int FloristId, int ModuleId);
    }
}
