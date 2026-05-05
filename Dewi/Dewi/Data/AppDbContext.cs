using Dewi.Models;
using Microsoft.EntityFrameworkCore;

namespace Dewi.Data
{
    public class AppDbContext:DbContext
    {

        public DbSet<Hero> Heros { get; set; }
        public DbSet<HeroInfo> HeroInfos { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
