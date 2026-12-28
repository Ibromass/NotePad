using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace NotePad.Context
{
    public class NoteDbContext : DbContext
    {

        public NoteDbContext(DbContextOptions<NoteDbContext> options)
            : base(options)
        {
        }

        public DbSet<Models.Note> Notes { get; set; }
    }
}
