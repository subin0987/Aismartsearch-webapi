using ClassLibrary1.Domain;
using Microsoft.EntityFrameworkCore;

namespace aismartsearch.Data
{
    public class Aismartdbcontext : DbContext
    {
        public Aismartdbcontext(DbContextOptions<Aismartdbcontext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Rule> Rules { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Chat> Chats { get; set; }

    }
    
    
}
