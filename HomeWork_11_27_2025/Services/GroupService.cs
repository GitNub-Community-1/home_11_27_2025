using HomeWork_11_27_2025.Data;
using HomeWork_11_27_2025.Entity;
using Microsoft.EntityFrameworkCore;

namespace HomeWork_11_27_2025.Services;

public class GroupService(ApplicationDbContext connection) : IGroupService
{
    public async Task<Group> AddGroup(Group group)
    {
        connection.Groups.Add(group);
        await connection.SaveChangesAsync();
        return group;
    }

    public async Task<Group> UpdateGroup(Group group)
    {
        connection.Groups.Update(group);
        await connection.SaveChangesAsync();
        return group;
    }

    public async Task<int> Delete(int id)
    {
        var group = connection.Groups.FindAsync(id);
        connection.Remove(group);
        var i = await connection.SaveChangesAsync();
        return i;
    }

    public async Task<List<Group>> GetGroups()
    {
        var list = await connection.Groups.ToListAsync();
        return  list;
    }

    public async Task<Group?>? GetGroupById(int id)
    {
        return await connection.Groups.FirstOrDefaultAsync(b => b.Id == id);
    }
}