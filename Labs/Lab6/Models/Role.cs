namespace BookManagement.Models
{
    public class Role
    {
        public int RoleId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        //Navigation property
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
