using HomeWork_11_27_2025.Entity;
using HomeWork_11_27_2025.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeWork_11_27_2025.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartController(IParticipantService  prService) : ControllerBase
{
    [HttpPost]
    public async Task<Participant> AddPart(Participant participant)
    {
        var participant_ = await prService.AddPart(participant);
        return participant_;
    }

    [HttpPut]
    public async Task<Participant> UpdatePart(Participant participant)
    {
        var part = await prService.UpdatePart(participant);
        return part;
    }

    [HttpDelete]
    public async Task<string> DeletePart(int id)
    {
        var result = (await prService.DeletePart(id)) > 0 ? "Deleted Succefully!" : "Deleted not succefully!";
        return result;
    }

    [HttpGet]
    public async Task<List<Participant>> GetParts()
    {
        var participants = await prService.GetParticipants();
        return participants;
    }

    [HttpGet("Id")]
    public async Task<Participant?> GetPartById(int id)
    {
        var participant = await prService.GetPartById(id);
        return participant;
    }
}