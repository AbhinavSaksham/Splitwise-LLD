using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public class UserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _users = new();

    public User Add(User user)
    {
        if (_users.ContainsKey(user.Id))
        {
            throw new InvalidOperationException(
                $"User with ID {user.Id} already exists.");
        }

        _users[user.Id] = user;

        return user;
    }

    public User? GetById(int id)
    {
        _users.TryGetValue(id, out var user);

        return user;
    }

    public User? GetByName(string name)
    {
        return _users.Values.FirstOrDefault(
            user => user.Name.Equals(
                name,
                StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyCollection<User> GetAll()
    {
        return _users.Values.ToList();
    }

    public bool Exists(int id)
    {
        return _users.ContainsKey(id);
    }
}