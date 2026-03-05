using System.ComponentModel.DataAnnotations;

namespace simpleJWTExample.DataAccess.Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string? UserName { get; set; }
        public string? PasswordHash { get; set; }
        public string? Role { get; set; } = "User";
    }
}
