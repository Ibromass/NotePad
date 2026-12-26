using NotePad.Models;

namespace NotePad.Repositories
{
    public class INoteRepository
    {
        Task<List<Note>> GetAllAsync(string userId, string? searchTerm);
        Task<Note?> GetByIdAsync(int id, string userId);
        Task AddAsync(Note note);
        Task UpdateAsync(Note note);
        Task DeleteAsync(Note note);
    }
}
