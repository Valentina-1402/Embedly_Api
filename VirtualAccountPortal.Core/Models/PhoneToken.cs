namespace VirtualAccountPortal.Core.Models
{
    public class PhoneToken
    {
        [Key]
        public int Id { get; set; }

        public string Token { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ExpireDate { get; set; }
    }
}