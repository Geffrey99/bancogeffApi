using bancogeff.Models;
using Microsoft.EntityFrameworkCore;

namespace bancogeff.Data
{
    public class TableDB : DbContext
    {
        public TableDB(DbContextOptions<TableDB> options)
            : base(options)
        {
        }

        public DbSet<Movimiento> Movimientos { get; set; }
    }
}
