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
        string TrackClick(int DeepLinkId, int ModuleId);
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
            return (from deepLink in db.DeepLink
                    where deepLink.ModuleId == ModuleId
                    join category in db.Category on deepLink.CategoryId equals category.CategoryId into categoryJoin
                    from category in categoryJoin.DefaultIfEmpty()
                    select new Models.DeepLink
                    {
                        DeepLinkId = deepLink.DeepLinkId,
                        ModuleId = deepLink.ModuleId,
                        CategoryId = deepLink.CategoryId,
                        Name = deepLink.Name,
                        Url = deepLink.Url,
                        Description = deepLink.Description,
                        Slug = deepLink.Slug,
                        ClickCount = deepLink.ClickCount,
                        IsActive = deepLink.IsActive,
                        CreatedBy = deepLink.CreatedBy,
                        CreatedOn = deepLink.CreatedOn,
                        ModifiedBy = deepLink.ModifiedBy,
                        ModifiedOn = deepLink.ModifiedOn,
                        CategoryName = category != null ? category.Name : null,
                        CategorySlug = category != null ? category.Slug : null
                    }).ToList();
        }

        public Models.DeepLink GetDeepLink(int DeepLinkId)
        {
            return GetDeepLink(DeepLinkId, true);
        }

        public Models.DeepLink GetDeepLink(int DeepLinkId, bool tracking)
        {
            using var db = _factory.CreateDbContext();
            Models.DeepLink deepLink = tracking
                ? db.DeepLink.FirstOrDefault(item => item.DeepLinkId == DeepLinkId)
                : db.DeepLink.AsNoTracking().FirstOrDefault(item => item.DeepLinkId == DeepLinkId);

            if (deepLink != null)
            {
                Models.Category category = db.Category.AsNoTracking().FirstOrDefault(item => item.CategoryId == deepLink.CategoryId);
                deepLink.CategoryName = category?.Name;
                deepLink.CategorySlug = category?.Slug;
            }

            return deepLink;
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

        public string TrackClick(int DeepLinkId, int ModuleId)
        {
            using var db = _factory.CreateDbContext();
            var deepLink = db.DeepLink.FirstOrDefault(item => item.DeepLinkId == DeepLinkId && item.ModuleId == ModuleId)
                ?? db.DeepLink.FirstOrDefault(item => item.DeepLinkId == DeepLinkId);
            if (deepLink == null)
            {
                return null;
            }

            deepLink.ClickCount++;
            db.SaveChanges();
            return deepLink.Url;
        }
    }
}
