using Oqtane.Models;
using Oqtane.Modules;

namespace GIBS.Module.DeepLink
{
    public class ModuleInfo : IModule
    {
        public ModuleDefinition ModuleDefinition => new ModuleDefinition
        {
            Name = "DeepLink",
            Description = "SEO DeepLink Module for Oqtane",
            Version = "11.0.0",
            ServerManagerType = "GIBS.Module.DeepLink.Manager.DeepLinkManager, GIBS.Module.DeepLink.Server.Oqtane",
            ReleaseVersions = "1.0.0,1.0.1,11.0.0",
            Dependencies = "GIBS.Module.DeepLink.Shared.Oqtane",
            PackageName = "GIBS.Module.DeepLink" 
        };
    }
}
