using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;

namespace GIBS.Module.Florist.Repository
{
    public class FloristRepository : IFloristRepository, ITransientService
    {
        private readonly IDbContextFactory<FloristContext> _factory;

        public FloristRepository(IDbContextFactory<FloristContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.Florist> GetFlorists(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.Florist.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public Models.Florist GetFlorist(int FloristId)
        {
            return GetFlorist(FloristId, true);
        }

        public Models.Florist GetFlorist(int FloristId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.Florist.Find(FloristId);
            }
            else
            {
                return db.Florist.AsNoTracking().FirstOrDefault(item => item.FloristId == FloristId);
            }
        }

        public Models.Florist AddFlorist(Models.Florist Florist)
        {
            using var db = _factory.CreateDbContext();
            db.Florist.Add(Florist);
            db.SaveChanges();
            return Florist;
        }

        public Models.Florist UpdateFlorist(Models.Florist Florist)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(Florist).State = EntityState.Modified;
            db.SaveChanges();
            return Florist;
        }

        public void DeleteFlorist(int FloristId)
        {
            using var db = _factory.CreateDbContext();
            Models.Florist Florist = db.Florist.Find(FloristId);
            db.Florist.Remove(Florist);
            db.SaveChanges();
        }
    }
}
