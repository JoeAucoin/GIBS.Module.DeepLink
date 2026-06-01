using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Oqtane.Shared;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using GIBS.Module.DeepLink.Services;
using Oqtane.Controllers;
using System.Net;
using System.Threading.Tasks;

namespace GIBS.Module.DeepLink.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class DeepLinkController : ModuleControllerBase
    {
        private readonly IDeepLinkService _DeepLinkService;

        public DeepLinkController(IDeepLinkService DeepLinkService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _DeepLinkService = DeepLinkService;
        }

        // GET: api/<controller>?moduleid=x
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<Models.DeepLink>> Get(string moduleid)
        {
            int ModuleId;
            if (int.TryParse(moduleid, out ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return await _DeepLinkService.GetDeepLinksAsync(ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Get Attempt {ModuleId}", moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<Models.DeepLink> Get(int id, int moduleid)
        {
            Models.DeepLink DeepLink = await _DeepLinkService.GetDeepLinkAsync(id, moduleid);
            if (DeepLink != null && IsAuthorizedEntityId(EntityNames.Module, DeepLink.ModuleId))
            {
                return DeepLink;
            }
            else
            { 
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Get Attempt {DeepLinkId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.DeepLink> Post([FromBody] Models.DeepLink DeepLink)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, DeepLink.ModuleId))
            {
                DeepLink = await _DeepLinkService.AddDeepLinkAsync(DeepLink);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Post Attempt {DeepLink}", DeepLink);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                DeepLink = null;
            }
            return DeepLink;
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.DeepLink> Put(int id, [FromBody] Models.DeepLink DeepLink)
        {
            if (ModelState.IsValid && DeepLink.DeepLinkId == id && IsAuthorizedEntityId(EntityNames.Module, DeepLink.ModuleId))
            {
                DeepLink = await _DeepLinkService.UpdateDeepLinkAsync(DeepLink);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Put Attempt {DeepLink}", DeepLink);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                DeepLink = null;
            }
            return DeepLink;
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task Delete(int id, int moduleid)
        {
            Models.DeepLink DeepLink = await _DeepLinkService.GetDeepLinkAsync(id, moduleid);
            if (DeepLink != null && IsAuthorizedEntityId(EntityNames.Module, DeepLink.ModuleId))
            {
                await _DeepLinkService.DeleteDeepLinkAsync(id, DeepLink.ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized DeepLink Delete Attempt {DeepLinkId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            }
        }
    }
}
