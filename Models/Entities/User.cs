using System.ComponentModel.DataAnnotations;

namespace MobileAuthWeb.Models.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; }
    
        public string Email { get; set; }
        [Required]
        public string PasswordHash { get; set; }

    }
}
