using Splitwise.Domain.Entities;

namespace Splitwise.Services;

public interface IGroupService
{
    Group CreateGroup(string name);

    void AddUserToGroup(int groupId, int userId);

    Group GetGroup(int groupId);

    IReadOnlyCollection<Group> GetAllGroups();
}