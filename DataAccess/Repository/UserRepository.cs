using DataAccess.Interface;

namespace OneView_API.DLA
{
    public class UserRepository : IUserRepository
    {
        // Hard coded for now
        // TODO: Change to DB
        private static readonly List<User> Users = new()
        {
            new User { Username = "user", Password = "pass", Role = "User" },
            new User { Username = "admin", Password = "adminpass", Role = "Admin" }
        };

        public User? GetUser(string username, string password)
        {
            return Users.Find(u => u.Username == username && u.Password == password);
        }
    }

    public class User
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
    }
}
