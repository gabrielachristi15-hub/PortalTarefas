
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Data
{
    public class PortalTarefasDbContext :
        IdentityDbContext<ApplicationUser, IdentityRole<int>, int>
    {
        public PortalTarefasDbContext(
            DbContextOptions<PortalTarefasDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tarefa> Tarefas => Set<Tarefa>();

        public DbSet<AuditoriaTarefa> AuditoriasTarefas =>
            Set<AuditoriaTarefa>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tarefa>(entity =>
            {
                entity.ToTable("Tarefas");

                entity.HasKey(t => t.Id);

                entity.Property(t => t.Titulo)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(t => t.Descricao)
                    .HasMaxLength(500);

                entity.HasIndex(t => t.Concluida);

                entity.Property(t => t.RowVersion)
                    .IsRowVersion();
            });

            modelBuilder.Entity<AuditoriaTarefa>(entity =>
            {
                entity.ToTable("AuditoriasTarefas");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.Acao)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.HasOne<Tarefa>()
                    .WithMany()
                    .HasForeignKey(a => a.TarefaId);
            });
        }
    }
}
