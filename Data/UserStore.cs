using UserManagementAPI.Models;

namespace UserManagementAPI.Data
{
    public static class UserStore
    {
        public static List<User> Users { get; set; } = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john@test.com" },
            new User { Id = 2, Name = "Jane Doe", Email = "jane@test.com" }
        };
    }
}