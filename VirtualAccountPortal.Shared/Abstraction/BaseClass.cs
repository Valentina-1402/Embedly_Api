namespace VirtualAccountPortal.Shared.Abstraction
{
    public class BaseClass
    {
        public BaseClass()
        {
            Id = Guid.NewGuid();
            AddedDate = DateTime.UtcNow.AddDays(1);
        }

        public Guid Id { get; set; }
        public DateTime AddedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}