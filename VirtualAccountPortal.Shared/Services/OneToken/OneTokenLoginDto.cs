using System.ComponentModel.DataAnnotations;

namespace VirtualAccountPortal.Shared.Services.OneToken
{
    public class OneTokenLoginDto
    {
        [Required]
        [EmailAddress]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}