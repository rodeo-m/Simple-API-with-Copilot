using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IEnumerable<User> GetAll(int page, int pageSize);
    User? GetById(int id);
    (User? User, string? Error) Create(UserRequest request);
    (User? User, string? Error, bool NotFound) Update(int id, UserRequest request);
    bool Delete(int id);
}

public class InMemoryUserService : IUserService
{
    private readonly ConcurrentDictionary<int, User> _users = new();
    private readonly object _lock = new();
    private int _nextId = 1;

    public InMemoryUserService()
    {
        // Seed data
        Create(new UserRequest { Name = "Alice Johnson", Email = "alice@example.com", Age = 30 });
        Create(new UserRequest { Name = "Bob Smith", Email = "bob@example.com", Age = 25 });
    }

    public IEnumerable<User> GetAll(int page, int pageSize) =>
        _users.Values.OrderBy(u => u.Id).Skip((page - 1) * pageSize).Take(pageSize);

    public User? GetById(int id) => _users.TryGetValue(id, out var user) ? user : null;

    public (User? User, string? Error) Create(UserRequest request)
    {
        lock (_lock)
        {
            if (EmailInUse(request.Email!, null))
                return (null, "A user with this email already exists.");

            var user = new User
            {
                Id = _nextId++,
                Name = request.Name!.Trim(),
                Email = request.Email!.Trim(),
                Age = request.Age
            };
            _users[user.Id] = user;
            return (user, null);
        }
    }

    public (User? User, string? Error, bool NotFound) Update(int id, UserRequest request)
    {
        lock (_lock)
        {
            if (!_users.TryGetValue(id, out var existing))
                return (null, null, true);

            if (EmailInUse(request.Email!, id))
                return (null, "A user with this email already exists.", false);

            existing.Name = request.Name!.Trim();
            existing.Email = request.Email!.Trim();
            existing.Age = request.Age;
            return (existing, null, false);
        }
    }

    public bool Delete(int id) => _users.TryRemove(id, out _);

    private bool EmailInUse(string email, int? ignoreId) =>
        _users.Values.Any(u => u.Id != ignoreId &&
            string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
}
