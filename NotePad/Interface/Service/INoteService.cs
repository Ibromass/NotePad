using NotePad.Models;

namespace NotePad.Interface.Service
{
    public interface INoteService
    {
        Task<List<Note>> GetAllAsync(string? searchTerm);
        Task<Note?> GetByIdAsync(Guid id);
        Task CreateAsync(Note note);
        Task UpdateAsync(Note note);
        Task DeleteAsync(Guid id);
    }
}
