using UserManagementAPI.Models;

namespace UserManagementAPI.Data;

public class UserRepository
{
    private readonly List<User> _users =
    [
        new User { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", Age = 28 },
        new User { Id = 2, Name = "Bob Smith", Email = "bob@example.com", Age = 34 }
    ];

    public List<User> GetAll() => _users;

    public User? GetById(int id) => _users.FirstOrDefault(user => user.Id == id);

    public User Add(User user)
    {
        _users.Add(user);
        return user;
    }

    public bool Remove(int id)
    {
        var existing = GetById(id);
        if (existing is null)
        {
            return false;
        }

        _users.Remove(existing);
        return true;
    }

    public int NextId()
    {
        return _users.Count == 0 ? 1 : _users.Max(user => user.Id) + 1;
    }
}
