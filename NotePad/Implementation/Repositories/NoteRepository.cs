using NotePad.Models;
using Microsoft.EntityFrameworkCore;
using NotePad.Interface.Repository;
using NotePad.Context;

namespace NotePad.Implementation.Repositories
{
    public class NoteRepository : INoteRepository
    {
        private readonly NoteDbContext _context;

        public NoteRepository(NoteDbContext context)
        {
            _context = context;
        }

        public async Task<List<Note>> GetAllAsync(string? searchTerm)
        {
            var query = _context.Notes
                .Where(n => !n.IsArchived);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(n => n.Title.Contains(searchTerm)
                    || n.Content.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(n => n.IsPinned)
                .ThenByDescending(n => n.UpdatedAt)
                .ToListAsync();
        }

        public async Task<Note?> GetByIdAsync(Guid id)
        {
            return await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id );
        }

        public async Task AddAsync(Note note)
        {
            note.CreatedAt = DateTime.UtcNow;
            note.UpdatedAt = DateTime.UtcNow;
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Note note)
        {
            note.UpdatedAt = DateTime.UtcNow;
            _context.Notes.Update(note);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Note note)
        {
            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
        }
    }
}
