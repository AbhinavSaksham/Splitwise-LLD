using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public interface IGroupRepository
{
    Group Add(Group group);

    Group? GetById(int id);

    IReadOnlyCollection<Group> GetAll();
}