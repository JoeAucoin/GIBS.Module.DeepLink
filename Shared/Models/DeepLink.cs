using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Oqtane.Models;

namespace GIBS.Module.DeepLink.Models
{
    [Table("GIBS_DeepLink")]
    public class DeepLink : ModelBase
    {
        [Key]
        public int DeepLinkId { get; set; }
        public int ModuleId { get; set; }
        public int CategoryId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public string Description { get; set; }
        public string Slug { get; set; }
        public int ClickCount { get; set; } = 0; 
        public bool IsActive { get; set; } = true;

        [NotMapped]
        public string CategoryName { get; set; }
        [NotMapped]
        public string CategorySlug { get; set; }


    }
}
