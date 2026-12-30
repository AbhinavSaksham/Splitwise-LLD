using Splitwise.Domain.Entities;

namespace Splitwise.Repositories;

public class GroupRepository : IGroupRepository
{
    private readonly Dictionary<int, Group> _groups = new();

    public Group Add(Group group)
    {
        if (_groups.ContainsKey(group.Id))
        {
            throw new InvalidOperationException(
                $"Group with ID {group.Id} already exists.");
        }

        _groups[group.Id] = group;

        return group;
    }

    public Group? GetById(int id)
    {
        _groups.TryGetValue(id, out var group);

        return group;
    }

    public IReadOnlyCollection<Group> GetAll()
    {
        return _groups.Values.ToList();
    }
}