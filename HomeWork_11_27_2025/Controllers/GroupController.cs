using HomeWork_11_27_2025.Entity;
using HomeWork_11_27_2025.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeWork_11_27_2025.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController(IGroupService  groupService) : ControllerBase
{
    [HttpPost]
    public async Task<Group> AddGroup(Group group)
    {
        var group_ = await groupService.AddGroup(group);
        return group;
    }

    [HttpPut]
    public async Task<Group> UpdateGroup(Group group)
    {
        var group_ = await groupService.UpdateGroup(group);
        return group_;
    }

    [HttpDelete]
    public async Task<string> DeleteGroup(int id)
    {
        var result = (await groupService.Delete(id)) > 0 ? "Deleted Succefully!" : "Deleted not succefully!";
        return result;
    }

    [HttpGet]
    public async Task<List<Group>> GetGroups()
    {
        var groups = await groupService.GetGroups();
        return groups;
    }

    [HttpGet("Id")]
    public async Task<Group?> GetGroupById(int id)
    {
        var group = await groupService.GetGroupById(id);
        return group;
    }
}