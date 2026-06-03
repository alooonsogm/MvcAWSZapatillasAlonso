using Microsoft.EntityFrameworkCore;
using MvcAWSZapatillasAlonso.Models;

namespace MvcAWSZapatillasAlonso.Data
{
    public class ZapatillasContext : DbContext
    {
        public ZapatillasContext( DbContextOptions<ZapatillasContext> context ) : base(context)
        {

        }

        public DbSet<Zapatilla> Zapatillas { get; set; }
    }
}
