using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Models;
using Oqtane.Security;
using Oqtane.Shared;
using GIBS.Module.Florist.Repository;

namespace GIBS.Module.Florist.Services
{
    public class ServerFloristService : IFloristService
    {
        private readonly IFloristRepository _FloristRepository;
        private readonly IUserPermissions _userPermissions;
        private readonly ILogManager _logger;
        private readonly IHttpContextAccessor _accessor;
        private readonly Alias _alias;

        public ServerFloristService(IFloristRepository FloristRepository, IUserPermissions userPermissions, ITenantManager tenantManager, ILogManager logger, IHttpContextAccessor accessor)
        {
            _FloristRepository = FloristRepository;
            _userPermissions = userPermissions;
            _logger = logger;
            _accessor = accessor;
            _alias = tenantManager.GetAlias();
        }

        public Task<List<Models.Florist>> GetFloristsAsync(int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_FloristRepository.GetFlorists(ModuleId).ToList());
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Get Attempt {ModuleId}", ModuleId);
                return null;
            }
        }

        public Task<Models.Florist> GetFloristAsync(int FloristId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.View))
            {
                return Task.FromResult(_FloristRepository.GetFlorist(FloristId));
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Get Attempt {FloristId} {ModuleId}", FloristId, ModuleId);
                return null;
            }
        }

        public Task<Models.Florist> AddFloristAsync(Models.Florist Florist)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, Florist.ModuleId, PermissionNames.Edit))
            {
                Florist = _FloristRepository.AddFlorist(Florist);
                _logger.Log(LogLevel.Information, this, LogFunction.Create, "Florist Added {Florist}", Florist);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Add Attempt {Florist}", Florist);
                Florist = null;
            }
            return Task.FromResult(Florist);
        }

        public Task<Models.Florist> UpdateFloristAsync(Models.Florist Florist)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, Florist.ModuleId, PermissionNames.Edit))
            {
                Florist = _FloristRepository.UpdateFlorist(Florist);
                _logger.Log(LogLevel.Information, this, LogFunction.Update, "Florist Updated {Florist}", Florist);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Update Attempt {Florist}", Florist);
                Florist = null;
            }
            return Task.FromResult(Florist);
        }

        public Task DeleteFloristAsync(int FloristId, int ModuleId)
        {
            if (_userPermissions.IsAuthorized(_accessor.HttpContext.User, _alias.SiteId, EntityNames.Module, ModuleId, PermissionNames.Edit))
            {
                _FloristRepository.DeleteFlorist(FloristId);
                _logger.Log(LogLevel.Information, this, LogFunction.Delete, "Florist Deleted {FloristId}", FloristId);
            }
            else
            {
                _logger.Log(LogLevel.Error, this, LogFunction.Security, "Unauthorized Florist Delete Attempt {FloristId} {ModuleId}", FloristId, ModuleId);
            }
            return Task.CompletedTask;
        }
    }
}
