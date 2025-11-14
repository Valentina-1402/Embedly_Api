namespace VirtualAccountPortal.Core.Dtos.Admin
{
    public class CreateAdminDto
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    public class EditAdminDto
    {
        public Guid AdminUserId { get; set; }
        public string Role { get; set; }
    }

    public class GetAllAdminDto
    {
        public Guid AdminUserId { get; set; }
        public string StaffName { get; set; }
        public string Role { get; set; }
        public string Email { get; set; }
    }
}