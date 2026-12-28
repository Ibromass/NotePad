using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NotePad.Interface.Repository;
using NotePad.Models;


namespace NotePad.Controllers
{
    public class NoteController : Controller 
    {
        private readonly INoteRepository _notes;

        public NoteController(INoteRepository notes)
        {
            _notes = notes;
        }

 

        public async Task<IActionResult> Index(string? searchTerm)
        {
            var notes = await _notes.GetAllAsync(searchTerm);
            ViewData["SearchTerm"] = searchTerm;
            return View(notes);
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var note = await _notes.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Note note)
        {
            if (!ModelState.IsValid) return View(note);

            await _notes.AddAsync(note);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var note = await _notes.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Note note)
        {
            if (id != note.Id) return NotFound();
            if (!ModelState.IsValid) return View(note);

            var existing = await _notes.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Title = note.Title;
            existing.Content = note.Content;
            existing.IsPinned = note.IsPinned;
            existing.IsArchived = note.IsArchived;

            await _notes.UpdateAsync(existing);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(Guid id)
        {
            var note = await _notes.GetByIdAsync(id);
            if (note == null) return NotFound();
            return View(note);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var note = await _notes.GetByIdAsync(id);
            if (note == null) return NotFound();

            await _notes.DeleteAsync(note);
            return RedirectToAction(nameof(Index));
        }
    }
}
