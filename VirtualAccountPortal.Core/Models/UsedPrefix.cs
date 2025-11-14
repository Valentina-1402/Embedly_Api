using System.ComponentModel.DataAnnotations.Schema;

namespace VirtualAccountPortal.Core.Models
{
    public class UsedPrefix
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Prefix { get; set; }
        public DateTime UsedOn { get; set; }
    }
}