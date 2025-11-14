using Microsoft.EntityFrameworkCore;

namespace VirtualAccountPortal.Core.Models
{
    public class EmbedlyConfig
    {
        [Key]
        public int Id { get; set; }

        public string ConfigKey { get; set; }
        public string ConfigValue { get; set; }
    }
}