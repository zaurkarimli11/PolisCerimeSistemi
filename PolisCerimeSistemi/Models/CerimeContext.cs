using Microsoft.EntityFrameworkCore;

namespace PolisCerimeSistemi.Models
{
    public class CerimeContext : DbContext
    {
        public CerimeContext(DbContextOptions<CerimeContext> options) : base(options) { }
        public DbSet<Cerime> Cerimeler { get; set; }
    }
}