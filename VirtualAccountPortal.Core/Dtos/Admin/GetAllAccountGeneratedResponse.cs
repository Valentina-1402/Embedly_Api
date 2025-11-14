namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class GetAllAccountGeneratedResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public DateTime DateAdded { get; set; }
    }
}