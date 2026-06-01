using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;
using Oqtane.Modules;

namespace GIBS.Module.DeepLink.Repository
{
    public interface IDeepLinkRepository
    {
        IEnumerable<Models.DeepLink> GetDeepLinks(int ModuleId);
        Models.DeepLink GetDeepLink(int DeepLinkId);
        Models.DeepLink GetDeepLink(int DeepLinkId, bool tracking);
        Models.DeepLink AddDeepLink(Models.DeepLink DeepLink);
        Models.DeepLink UpdateDeepLink(Models.DeepLink DeepLink);
        void DeleteDeepLink(int DeepLinkId);
    }

    public class DeepLinkRepository : IDeepLinkRepository, ITransientService
    {
        private readonly IDbContextFactory<DeepLinkContext> _factory;

        public DeepLinkRepository(IDbContextFactory<DeepLinkContext> factory)
        {
            _factory = factory;
        }

        public IEnumerable<Models.DeepLink> GetDeepLinks(int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            return db.DeepLink.Where(item => item.ModuleId == ModuleId).ToList();
        }

        public Models.DeepLink GetDeepLink(int DeepLinkId)
        {
            return GetDeepLink(DeepLinkId, true);
        }

        public Models.DeepLink GetDeepLink(int DeepLinkId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            if (tracking)
            {
                return db.DeepLink.Find(DeepLinkId);
            }
            else
            {
                return db.DeepLink.AsNoTracking().FirstOrDefault(item => item.DeepLinkId == DeepLinkId);
            }
        }

        public Models.DeepLink AddDeepLink(Models.DeepLink DeepLink)
        {
            using var db = _factory.CreateDbContext();
            db.DeepLink.Add(DeepLink);
            db.SaveChanges();
            return DeepLink;
        }

        public Models.DeepLink UpdateDeepLink(Models.DeepLink DeepLink)
        {
            using var db = _factory.CreateDbContext();
            db.Entry(DeepLink).State = EntityState.Modified;
            db.SaveChanges();
            return DeepLink;
        }

        public void DeleteDeepLink(int DeepLinkId)
        {
            using var db = _factory.CreateDbContext();
            Models.DeepLink DeepLink = db.DeepLink.Find(DeepLinkId);
            db.DeepLink.Remove(DeepLink);
            db.SaveChanges();
        }
    }
}
