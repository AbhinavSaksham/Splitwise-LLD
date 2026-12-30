using Splitwise.Domain.Entities;

namespace Splitwise.Services;

public interface IUserService
{
    User CreateUser(string name);

    User GetUser(int userId);

    User GetUserByName(string name);

    IReadOnlyCollection<User> GetAllUsers();
}