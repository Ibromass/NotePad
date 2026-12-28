using NotePad.Models;

namespace NotePad.Interface.Repository
{
    public interface INoteRepository
    {
        Task<List<Note>> GetAllAsync(string? searchTerm);
        Task<Note?> GetByIdAsync(Guid id);
        Task AddAsync(Note note);
        Task UpdateAsync(Note note);
        Task DeleteAsync(Note note);
    }
}
