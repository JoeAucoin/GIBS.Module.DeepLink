using Oqtane.Models;
using Oqtane.Modules;

namespace GIBS.Module.DeepLink.DeepLinkLinks
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "DeepLink Links",
            Description = "SEO DeepLink Links Module for Oqtane",
            Version = "1.0.0",
            ServerManagerType = "GIBS.Module.DeepLink.Manager.DeepLinkManager, GIBS.Module.DeepLink.Server.Oqtane",
            ReleaseVersions = "1.0.0",
            Dependencies = "GIBS.Module.DeepLink.Shared.Oqtane",
            PackageName = "GIBS.Module.DeepLink" 
        };
    }
}
