using Microsoft.EntityFrameworkCore;
using ConnectPlus.Models;

namespace ConnectPlus.BdContext
{
    public class EventContext : DbContext
    {
        public EventContext(DbContextOptions<EventContext> options)
            : base(options) { }

        public DbSet<Contato> Contato { get; set; }
        public DbSet<TipoContato> TiposContato { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TipoContato>().ToTable("TipoContato"); 
        }
    }
}