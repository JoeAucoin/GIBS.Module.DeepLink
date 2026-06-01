using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Oqtane.Modules;
using Oqtane.Repository;
using Oqtane.Infrastructure;
using Oqtane.Repository.Databases.Interfaces;

namespace GIBS.Module.DeepLink.Repository
{
    public class DeepLinkContext : DBContextBase, ITransientService, IMultiDatabase
    {
        public virtual DbSet<Models.DeepLink> DeepLink { get; set; }

        public DeepLinkContext(IDBContextDependencies DBContextDependencies) : base(DBContextDependencies)
        {
            // ContextBase handles multi-tenant database connections
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Models.DeepLink>().ToTable(ActiveDatabase.RewriteName("GIBSDeepLink"));
        }
    }
}
