using Microsoft.EntityFrameworkCore;
using ZapasPracticaKevinB.Models;

namespace ZapasPracticaKevinB.Data
{
    public class ZapasContext:DbContext
    {
        public ZapasContext(DbContextOptions<ZapasContext> options) : base(options) { }
        public DbSet<Zapatilla> Zapatillas { get; set; }
        public DbSet<ImagenZapatilla> ImagenZapatilla { get; set; }

    }
}
