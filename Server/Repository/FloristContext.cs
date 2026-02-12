using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;

namespace GIBS.Module.Florist.Repository
{
    public class FloristContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.Florist> Florist { get; set; }

        public FloristContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Models.Florist>().ToTable(ActiveDatabase.RewriteName("GIBSFlorist"));
        }
    }
}
