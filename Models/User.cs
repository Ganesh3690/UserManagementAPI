namespace UserManagementAPI.Models
{
    public class User
    {
        public int Id { get; set; }           // Changed from Guid to int
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Department { get; set; }
        public string? Role { get; set; }
    }
}
