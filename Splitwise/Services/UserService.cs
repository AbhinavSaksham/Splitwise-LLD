using Splitwise.Domain.Entities;
using Splitwise.Repositories;

namespace Splitwise.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IIdGenerator _idGenerator;

    public UserService(
        IUserRepository userRepository,
        IIdGenerator idGenerator)
    {
        _userRepository = userRepository;
        _idGenerator = idGenerator;
    }

    public User CreateUser(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "User name cannot be empty.");
        }

        var existingUser =
            _userRepository.GetByName(name);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                $"User '{name}' already exists.");
        }

        var user = new User(
            _idGenerator.NextUserId(),
            name);

        return _userRepository.Add(user);
    }

    public User GetUser(int userId)
    {
        var user = _userRepository.GetById(userId);

        if (user == null)
        {
            throw new KeyNotFoundException(
                $"User with ID {userId} not found.");
        }

        return user;
    }

    public User GetUserByName(string name)
    {
        var user = _userRepository.GetByName(name);

        if (user == null)
        {
            throw new KeyNotFoundException(
                $"User '{name}' not found.");
        }

        return user;
    }

    public IReadOnlyCollection<User> GetAllUsers()
    {
        return _userRepository.GetAll();
    }
}