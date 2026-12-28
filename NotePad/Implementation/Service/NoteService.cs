using NotePad.Interface.Repository;
using NotePad.Interface.Service;
using NotePad.Models;

namespace NotePad.Implementation.Service
{
    public class NoteService : INoteService
    {
        private readonly INoteRepository _notes;

        public NoteService(INoteRepository notes)
        {
            _notes = notes;
        }

        public async Task<List<Note>> GetAllAsync(string? searchTerm)
        {
            return await _notes.GetAllAsync(searchTerm);
        }

        public async Task<Note?> GetByIdAsync(Guid id)
        {
            return await _notes.GetByIdAsync(id);
        }

        public async Task CreateAsync(Note note)
        {
            await _notes.AddAsync(note);
        }

        public async Task UpdateAsync(Note note)
        {
            var existing = await _notes.GetByIdAsync(note.Id);
            if (existing == null) return;

            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.IsPinned = note.IsPinned;
            existing.IsArchived = note.IsArchived;

            await _notes.UpdateAsync(existing);
        }

        public async Task DeleteAsync(Guid id)
        {
            var note = await _notes.GetByIdAsync(id);
            if (note == null) return;

            await _notes.DeleteAsync(note);
        }
    }
}
