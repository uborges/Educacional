using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Data
{
    public class EducacionalContext : DbContext
    {
        public EducacionalContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Instituicao> Instituicoes { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Curso> Cursos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar relacionamentos
            modelBuilder.Entity<Departamento>()
                .HasOne(d => d.Instituicao)
                .WithMany()
                .HasForeignKey(d => d.InstituicaoID);

            modelBuilder.Entity<Curso>()
                .HasOne(c => c.Departamento)
                .WithMany()
                .HasForeignKey(c => c.DepartamentoID);

            base.OnModelCreating(modelBuilder);
        }
    }
}
