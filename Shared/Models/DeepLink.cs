using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Oqtane.Models;

namespace GIBS.Module.DeepLink.Models
{
    [Table("GIBSDeepLink")]
    public class DeepLink : ModelBase
    {
        [Key]
        public int DeepLinkId { get; set; }
        public int ModuleId { get; set; }
        public string Name { get; set; }
    }
}
