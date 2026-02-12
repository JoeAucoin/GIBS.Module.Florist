using GIBS.Module.Florist.Models;
using GIBS.Module.Florist.Repository;
using Oqtane.Enums;
using Oqtane.Infrastructure;
using Oqtane.Interfaces;
using Oqtane.Models;
using Oqtane.Modules;
using Oqtane.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace GIBS.Module.Florist.Manager
{
    public class FloristManager : MigratableModuleBase, IInstallable, IPortable, ISearchable, ISitemap
    {
        private readonly IFloristRepository _FloristRepository;
        private readonly IDBContextDependencies _DBContextDependencies;

        public FloristManager(IFloristRepository FloristRepository, IDBContextDependencies DBContextDependencies)
        {
            _FloristRepository = FloristRepository;
            _DBContextDependencies = DBContextDependencies;
        }

        public List<Sitemap> GetUrls(string alias, string path, Oqtane.Models.Module module)
        {
            var sitemapUrls = new List<Sitemap>();
            var florists = _FloristRepository.GetFlorists(module.ModuleId);
            

            // 1. Fetch your custom module data (e.g., from a repository)
            // 2. Loop through your items and create Sitemap objects
            // 3. Example of adding a dynamic detail page:

            foreach (var florist in florists)
            {
                sitemapUrls.Add(new Sitemap
                {
                    Url = $"{alias}/{path}?id={florist.FloristId}&details={florist.Name.Replace(" ", "-")}", // Construct the full URL
                    ModifiedOn = DateTime.UtcNow
                });
            }

           
            return sitemapUrls;
        }

        public bool Install(Tenant tenant, string version)
        {
            return Migrate(new FloristContext(_DBContextDependencies), tenant, MigrationType.Up);
        }

        public bool Uninstall(Tenant tenant)
        {
            return Migrate(new FloristContext(_DBContextDependencies), tenant, MigrationType.Down);
        }

        public string ExportModule(Oqtane.Models.Module module)
        {
            string content = "";
            List<Models.Florist> Florists = _FloristRepository.GetFlorists(module.ModuleId).ToList();
            if (Florists != null)
            {
                content = JsonSerializer.Serialize(Florists);
            }
            return content;
        }

        public void ImportModule(Oqtane.Models.Module module, string content, string version)
        {
            List<Models.Florist> Florists = null;
            if (!string.IsNullOrEmpty(content))
            {
                Florists = JsonSerializer.Deserialize<List<Models.Florist>>(content);
            }
            if (Florists != null)
            {
                foreach(var Florist in Florists)
                {
                    _FloristRepository.AddFlorist(new Models.Florist { ModuleId = module.ModuleId, Name = Florist.Name });
                }
            }
        }

        public Task<List<SearchContent>> GetSearchContentsAsync(PageModule pageModule, DateTime lastIndexedOn)
        {
           var searchContentList = new List<SearchContent>();

           foreach (var Florist in _FloristRepository.GetFlorists(pageModule.ModuleId))
           {
               if (Florist.ModifiedOn >= lastIndexedOn)
               {
                   searchContentList.Add(new SearchContent
                   {
                       EntityName = "GIBSFlorist",
                       EntityId = Florist.FloristId.ToString(),
                       Title = Florist.Name,
                       Body = Florist.Name,
                       ContentModifiedBy = Florist.ModifiedBy,
                       ContentModifiedOn = Florist.ModifiedOn
                   });
               }
           }

           return Task.FromResult(searchContentList);
        }
    }
}
