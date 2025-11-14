namespace VirtualAccountPortal.Core.Models
{
    public class EmailToken
    {
        [Key]
        public int Id { get; set; }

        public string? Token { get; set; }
        public string? Email { get; set; }
        public DateTime ExpireDate { get; set; }
    }
}