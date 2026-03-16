using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public class UserService
{
    private readonly UserRepository _userRepository;

    public UserService(UserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IEnumerable<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }

    public User? GetUserById(int id)
    {
        return _userRepository.GetById(id);
    }

    public User CreateUser(User user)
    {
        user.Id = _userRepository.NextId();

        // GitHub Copilot helped suggest this explicit clone to avoid mutating request-bound models
        // after persistence, which made debugging object state much easier.
        var newUser = new User
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age
        };

        return _userRepository.Add(newUser);
    }

    public User? UpdateUser(int id, User user)
    {
        var existingUser = _userRepository.GetById(id);
        if (existingUser is null)
        {
            return null;
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;
        existingUser.Age = user.Age;

        return existingUser;
    }

    public bool DeleteUser(int id)
    {
        return _userRepository.Remove(id);
    }
}
