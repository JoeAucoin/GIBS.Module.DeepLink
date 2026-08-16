using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using GIBS.Module.DeepLink.Repository;

namespace GIBS.Module.DeepLink.Services
{
    public class ServerDeepLinkService : IDeepLinkService
    {
        private readonly IDeepLinkRepository _DeepLinkRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ServerDeepLinkService(IDeepLinkRepository DeepLinkRepository, IUserPermissions userPermissions, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor)
        {
            _DeepLinkRepository = DeepLinkRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        public Task<List<Models.DeepLink>> GetDeepLinksAsync(int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_DeepLinkRepository.GetDeepLinks(ModuleId).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<Models.DeepLink> GetDeepLinkAsync(int DeepLinkId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_DeepLinkRepository.GetDeepLink(DeepLinkId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Get Attempt {DeepLinkId} {ModuleId}", DeepLinkId, ModuleId);
                return null;
            }
        }

        public Task<Models.DeepLink> AddDeepLinkAsync(Models.DeepLink DeepLink)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, DeepLink.ModuleId, PermissionNames.Edit))
            {
                DeepLink = _DeepLinkRepository.AddDeepLink(DeepLink);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "DeepLink Added {DeepLink}", DeepLink);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Add Attempt {DeepLink}", DeepLink);
                DeepLink = null;
            }
            return Task.FromResult(DeepLink);
        }

        public Task<Models.DeepLink> UpdateDeepLinkAsync(Models.DeepLink DeepLink)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, DeepLink.ModuleId, PermissionNames.Edit))
            {
                DeepLink = _DeepLinkRepository.UpdateDeepLink(DeepLink);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "DeepLink Updated {DeepLink}", DeepLink);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Update Attempt {DeepLink}", DeepLink);
                DeepLink = null;
            }
            return Task.FromResult(DeepLink);
        }

        public Task DeleteDeepLinkAsync(int DeepLinkId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.Edit))
            {
                _DeepLinkRepository.DeleteDeepLink(DeepLinkId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "DeepLink Deleted {DeepLinkId}", DeepLinkId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Delete Attempt {DeepLinkId} {ModuleId}", DeepLinkId, ModuleId);
            }
            return Task.CompletedTask;
        }

        public Task<string> TrackClickAsync(int DeepLinkId, int ModuleId)
        {
            return Task.FromResult(_DeepLinkRepository.TrackClick(DeepLinkId, ModuleId));
        }
    }
}
