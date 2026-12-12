using Oqtane.Models;
using Oqtane.Modules;

namespace GIBS.Module.Florist
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "Florist",
            Description = "Flower Module for The Florist One API",
            Version = "11.0.1",
            ServerManagerType = "GIBS.Module.Florist.Manager.FloristManager, GIBS.Module.Florist.Server.Oqtane",
            ReleaseVersions = "1.0.0,11.0.0,11.0.1",
            Dependencies = "GIBS.Module.Florist.Shared.Oqtane",
            PackageName = "GIBS.Module.Florist" 
        };
    }
}
