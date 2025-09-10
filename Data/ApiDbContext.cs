// Data/ApiDbContext.cs
using Microsoft.EntityFrameworkCore;
using MonitoramentoTiAPI.Models;

namespace MonitoramentoTiAPI.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options)
        {
        }

        public DbSet<Servidor> Servidores { get; set; }
    }
}