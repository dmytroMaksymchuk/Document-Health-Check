using Microsoft.EntityFrameworkCore;

namespace webapi.Data
{
    public class Mrc2Context : DbContext
    {
        public Mrc2Context(DbContextOptions<Mrc2Context> options) : base(options) { }
        
        public Mrc2Context() {}

        public DbSet<Mrc2Model> Mrc2 { get; set; }
    }
}
