using System.ComponentModel.DataAnnotations;

namespace BookManagement.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(200)]
        public string Fullname { get; set; }

        public string? Description { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public int Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public string? UserCode { get; set; }

        public bool IsLocked { get; set; } = false;

        public bool IsDeleted { get; set; } = false;

        public bool IsActive { get; set; } = true;

        public string? ActiveCode { get; set; }

        public string? Avatar { get; set; }

        public bool EmailConfirmed { get; set; }

        public string? ConnectionId { get; set; }

        // Navigation property
        public ICollection<Loan>? Loans { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
