using Microsoft.EntityFrameworkCore;
using Fiap.Banco.API.Models;

namespace Fiap.Banco.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Models.Banco> Bancos { get; set; }
        public DbSet<Models.Cliente> ClientesBanco { get; set; }

        public DbSet<Models.Agencia> AgenciaBanco { get; set; }
    }
}
