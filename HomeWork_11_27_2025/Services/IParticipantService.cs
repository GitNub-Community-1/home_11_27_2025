using HomeWork_11_27_2025.Entity;

namespace HomeWork_11_27_2025.Services;

public interface IParticipantService
{
    public Task<Participant> AddPart(Participant participant);
    public Task<Participant> UpdatePart(Participant participant);
    public Task<int> DeletePart(int id);
    public Task<List<Participant>> GetParticipants();
    public Task<Participant?>? GetPartById(int id);
}