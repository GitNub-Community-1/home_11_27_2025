using HomeWork_11_27_2025.Entity;

namespace HomeWork_11_27_2025.Services;

public interface IGroupService
{
    public Task<Group> AddGroup(Group group);
    public Task<Group> UpdateGroup(Group group);
    public Task<int> Delete(int id);
    public Task<List<Group>> GetGroups();
    public Task<Group?>? GetGroupById(int id);
}