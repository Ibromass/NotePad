using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;


namespace NotePad.DbContext
{
    public class NoteDbContext : IdentityDbContext<IdentityUser>
    {

        public NoteDbContext(DbContextOptions<NoteDbContext> options)
            : base(options)
        {
        }

        public DbSet<NotePad.Models.Note> Notes { get; set; }
    }
}
