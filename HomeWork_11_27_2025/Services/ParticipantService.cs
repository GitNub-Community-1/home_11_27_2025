using HomeWork_11_27_2025.Data;
using HomeWork_11_27_2025.Entity;
using Microsoft.EntityFrameworkCore;

namespace HomeWork_11_27_2025.Services;

public class ParticipantService(ApplicationDbContext connection) : IParticipantService
{
    public async Task<Participant> AddPart(Participant participant)
    {
        connection.Participants.Add(participant);
        await connection.SaveChangesAsync();
        return participant;
    }

    public async Task<Participant> UpdatePart(Participant participant)
    {
        connection.Participants.Update(participant);
        await connection.SaveChangesAsync();
        return participant;
    }

    public async Task<int> DeletePart(int id)
    {
        var participant = connection.Participants.FindAsync(id);
        connection.Remove(participant);
        var i = await connection.SaveChangesAsync();
        return i;
    }

    public async Task<List<Participant>> GetParticipants()
    {
        var list = await connection.Participants.ToListAsync();
        return  list;
    }

    public async Task<Participant?>? GetPartById(int id)
    {
        return await connection.Participants.FirstOrDefaultAsync(b => b.Id == id);
    }
}