using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using Oqtane.Shared;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using GIBS.Module.Florist.Services;
using Oqtane.Controllers;
using System.Net;
using System.Threading.Tasks;

namespace GIBS.Module.Florist.Controllers
{
    [Route(ControllerRoutes.ApiRoute)]
    public class FloristController : ModuleControllerBase
    {
        private readonly IFloristService _FloristService;

        public FloristController(IFloristService FloristService, ILogManager logger, IHttpContextAccessor accessor) : base(logger, accessor)
        {
            _FloristService = FloristService;
        }

        // GET: api/<controller>?moduleid=x
        [HttpGet]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<IEnumerable<Models.Florist>> Get(string moduleid)
        {
            int ModuleId;
            if (int.TryParse(moduleid, out ModuleId) && IsAuthorizedEntityId(EntityNames.Module, ModuleId))
            {
                return await _FloristService.GetFloristsAsync(ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Get Attempt {ModuleId}", moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // GET api/<controller>/5
        [HttpGet("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.ViewModule)]
        public async Task<Models.Florist> Get(int id, int moduleid)
        {
            Models.Florist Florist = await _FloristService.GetFloristAsync(id, moduleid);
            if (Florist != null && IsAuthorizedEntityId(EntityNames.Module, Florist.ModuleId))
            {
                return Florist;
            }
            else
            { 
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Get Attempt {FloristId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                return null;
            }
        }

        // POST api/<controller>
        [HttpPost]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.Florist> Post([FromBody] Models.Florist Florist)
        {
            if (ModelState.IsValid && IsAuthorizedEntityId(EntityNames.Module, Florist.ModuleId))
            {
                Florist = await _FloristService.AddFloristAsync(Florist);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Post Attempt {Florist}", Florist);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                Florist = null;
            }
            return Florist;
        }

        // PUT api/<controller>/5
        [HttpPut("{id}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task<Models.Florist> Put(int id, [FromBody] Models.Florist Florist)
        {
            if (ModelState.IsValid && Florist.FloristId == id && IsAuthorizedEntityId(EntityNames.Module, Florist.ModuleId))
            {
                Florist = await _FloristService.UpdateFloristAsync(Florist);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Put Attempt {Florist}", Florist);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                Florist = null;
            }
            return Florist;
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id}/{moduleid}")]
        [Authorize(Policy = PolicyNames.EditModule)]
        public async Task Delete(int id, int moduleid)
        {
            Models.Florist Florist = await _FloristService.GetFloristAsync(id, moduleid);
            if (Florist != null && IsAuthorizedEntityId(EntityNames.Module, Florist.ModuleId))
            {
                await _FloristService.DeleteFloristAsync(id, Florist.ModuleId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Delete Attempt {FloristId} {ModuleId}", id, moduleid);
                HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
            }
        }
    }
}
