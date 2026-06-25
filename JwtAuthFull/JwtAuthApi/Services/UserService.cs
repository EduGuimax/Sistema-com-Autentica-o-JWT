using JwtAuthApi.Data;
using JwtAuthApi.Models;
using Microsoft.Extensions.Configuration;

namespace JwtAuthApi.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;
        private readonly bool _demoMode;

        private static readonly List<User> DemoUsers = new()
        {
            new User { Id = 1, Username = "admin", Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"), Role = "admin" },
            new User { Id = 2, Username = "user", Password = BCrypt.Net.BCrypt.HashPassword("User@123"), Role = "user" }
        };

        public UserService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _demoMode = configuration.GetValue<bool>("DemoMode");
        }

        public User? GetByUsernameAndPassword(string username, string password)
        {
            if (_demoMode)
            {
                var demoUser = DemoUsers.FirstOrDefault(u =>
                    string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

                if (demoUser == null) return null;
                if (!BCrypt.Net.BCrypt.Verify(password, demoUser.Password)) return null;

                return demoUser;
            }

            var user = _context.Users.FirstOrDefault(u =>
                u.Username.ToLower() == username.ToLower());
            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;
            return user;
        }

        public User? GetByUsername(string username)
        {
            if (_demoMode)
            {
                return DemoUsers.FirstOrDefault(u =>
                    string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
            }

            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public List<User> GetAll()
        {
            if (_demoMode)
                return DemoUsers.ToList();

            return _context.Users.ToList();
        }

        public bool Add(User user)
        {
            if (_demoMode)
            {
                if (DemoUsers.Any(u => string.Equals(u.Username, user.Username, StringComparison.OrdinalIgnoreCase)))
                    return false;

                var nextId = DemoUsers.Any() ? DemoUsers.Max(u => u.Id) + 1 : 1;
                DemoUsers.Add(new User
                {
                    Id = nextId,
                    Username = user.Username,
                    Password = BCrypt.Net.BCrypt.HashPassword(user.Password),
                    Role = string.IsNullOrWhiteSpace(user.Role) ? "user" : user.Role
                });

                return true;
            }

            if (_context.Users.Any(u => u.Username == user.Username))
                return false;

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        public void Remove(string username)
        {
            if (_demoMode)
            {
                var demoUser = DemoUsers.FirstOrDefault(u =>
                    string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

                // Mantém o admin principal para não perder o acesso ao modo demo.
                if (demoUser != null && !string.Equals(demoUser.Username, "admin", StringComparison.OrdinalIgnoreCase))
                    DemoUsers.Remove(demoUser);

                return;
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
