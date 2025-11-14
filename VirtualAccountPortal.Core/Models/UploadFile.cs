namespace VirtualAccountPortal.Core.Models
{
    public class UploadFile
    {
        public Guid Id { get; set; }
        public string FileName { get; set; }
        public string FileUrl { get; set; }
        public Guid AccountUserId { get; set; } = Guid.NewGuid();
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
    }
}