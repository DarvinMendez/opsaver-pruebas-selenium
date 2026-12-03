using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using opsaver.Models;

namespace opsaver.Data
{
    public class OpsaverDbContext : IdentityDbContext<IdentityUser>
    {
        public OpsaverDbContext(DbContextOptions<OpsaverDbContext> options)
            : base(options)
        {
        }

        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Clinica> Clinicas { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Resena> Resenas { get; set; }
    }
}
