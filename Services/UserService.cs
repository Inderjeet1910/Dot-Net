using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        public UserService()
        {
            // Seed some initial data
            _users.Add(new User { Id = _nextId++, Name = "Alice Johnson", Email = "alice@techhive.com", Role = "Admin" });
            _users.Add(new User { Id = _nextId++, Name = "Bob Smith", Email = "bob@techhive.com", Role = "HR" });
            _users.Add(new User { Id = _nextId++, Name = "Carol White", Email = "carol@techhive.com", Role = "User" });
        }

        public List<User> GetAll() => _users;

        public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

        public User Add(User user)
        {
            user.Id = _nextId++;
            _users.Add(user);
            return user;
        }

        public User? Update(int id, User updated)
        {
            var existing = _users.FirstOrDefault(u => u.Id == id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.Email = updated.Email;
            existing.Role = updated.Role;
            return existing;
        }

        public bool Delete(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;
            _users.Remove(user);
            return true;
        }
    }
}