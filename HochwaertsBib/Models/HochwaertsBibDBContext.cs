using Microsoft.EntityFrameworkCore;
namespace HochwaertsBib.Models
{
    public class HochwaertsBibDBContext:DbContext
    {
        public DbSet<Buch> Buchs { get; set; }
        public DbSet<VerleihObjekt> VerleihObjekts { get; set; }
        public HochwaertsBibDBContext(DbContextOptions<HochwaertsBibDBContext> opt) : base(opt) { }
     }
}
