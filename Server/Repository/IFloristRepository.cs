using System.Collections.Generic;
using System.Threading.Tasks;

namespace GIBS.Module.Florist.Repository
{
    public interface IFloristRepository
    {
        IEnumerable<Models.Florist> GetFlorists(int ModuleId);
        Models.Florist GetFlorist(int FloristId);
        Models.Florist GetFlorist(int FloristId, bool tracking);
        Models.Florist AddFlorist(Models.Florist Florist);
        Models.Florist UpdateFlorist(Models.Florist Florist);
        void DeleteFlorist(int FloristId);
    }
}
