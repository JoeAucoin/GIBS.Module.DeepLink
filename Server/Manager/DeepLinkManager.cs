using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Oqtane.Modules;
using Oqtane.Models;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Enums;
using Oqtane.Repository;
using GIBS.Module.DeepLink.Repository;
using System.Threading.Tasks;

namespace GIBS.Module.DeepLink.Manager
{
    public class DeepLinkManager : MigratableModuleBase, IInstallable, IPortable, ISearchable
    {
        private readonly IDeepLinkRepository _DeepLinkRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public DeepLinkManager(IDeepLinkRepository DeepLinkRepository, IDBContextDependencies DBContextDependencies)
        {
            _DeepLinkRepository = DeepLinkRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new DeepLinkContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new DeepLinkContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            List<Models.DeepLink> DeepLinks = _DeepLinkRepository.GetDeepLinks(module.ModuleId).ToList();
            if (DeepLinks != null)
            {
                content = JsonSerializer.Serialize(DeepLinks);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Models.DeepLink> DeepLinks = null;
            if (!string.IsNullOrEmpty(content))
            {
                DeepLinks = JsonSerializer.Deserialize<List<Models.DeepLink>>(content);
            }
            if (DeepLinks != null)
            {
                foreach(var DeepLink in DeepLinks)
                {
                    _DeepLinkRepository.AddDeepLink(new Models.DeepLink { ModuleId = module.ModuleId, Name = DeepLink.Name });
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
           var searchContentList = new List<SearchContent>();

           foreach (var DeepLink in _DeepLinkRepository.GetDeepLinks(pageModule.ModuleId))
           {
               if (DeepLink.ModifiedOn >= lastIndexedOn)
               {
                   searchContentList.Add(new SearchContent
                   {
                       EntityName = "GIBS_DeepLink",
                       EntityId = DeepLink.DeepLinkId.ToString(),
                       Title = DeepLink.Name,
                       Body = DeepLink.Name,
                       ContentModifiedBy = DeepLink.ModifiedBy,
                       ContentModifiedOn = DeepLink.ModifiedOn
                   });
               }
           }

           return Task.FromResult(searchContentList);
        }
    }
}
