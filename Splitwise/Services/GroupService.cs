using Splitwise.Domain.Entities;
using Splitwise.Repositories;

namespace Splitwise.Services;

public class GroupService : IGroupService
{
    private readonly IGroupRepository _groupRepository;
    private readonly IUserRepository _userRepository;
    private readonly IIdGenerator _idGenerator;

    public GroupService(
        IGroupRepository groupRepository,
        IUserRepository userRepository,
        IIdGenerator idGenerator)
    {
        _groupRepository = groupRepository;
        _userRepository = userRepository;
        _idGenerator = idGenerator;
    }

    public Group CreateGroup(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Group name cannot be empty.");
        }

        var group = new Group(
            _idGenerator.NextGroupId(),
            name);

        return _groupRepository.Add(group);
    }

    public void AddUserToGroup(
        int groupId,
        int userId)
    {
        var group =
            _groupRepository.GetById(groupId);

        if (group == null)
        {
            throw new KeyNotFoundException(
                $"Group with ID {groupId} not found.");
        }

        var user =
            _userRepository.GetById(userId);

        if (user == null)
        {
            throw new KeyNotFoundException(
                $"User with ID {userId} not found.");
        }

        if (group.HasMember(userId))
        {
            throw new InvalidOperationException(
                $"User {userId} is already a member of group {groupId}.");
        }

        group.AddMember(userId);
    }

    public Group GetGroup(int groupId)
    {
        var group =
            _groupRepository.GetById(groupId);

        if (group == null)
        {
            throw new KeyNotFoundException(
                $"Group with ID {groupId} not found.");
        }

        return group;
    }

    public IReadOnlyCollection<Group> GetAllGroups()
    {
        return _groupRepository.GetAll();
    }
}