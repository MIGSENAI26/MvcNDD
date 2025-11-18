using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MvcNDD.Models;

namespace MvcNDD.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Gestor> Gestores { get; set; }
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<TerceiroSetor> TerceirosSetores { get; set; }
        public DbSet<DocumentoTemporario> DocumentosTemporarios { get; set; }
        public DbSet<DocumentoDefinitivo> DocumentosDefinitivos { get; set; }
    }
}
