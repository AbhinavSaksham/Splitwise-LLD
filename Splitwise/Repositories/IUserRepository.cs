using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public interface IUserRepository
{
    User Add(User user);

    User? GetById(int id);

    User? GetByName(string name);

    IReadOnlyCollection<User> GetAll();

    bool Exists(int id);
}