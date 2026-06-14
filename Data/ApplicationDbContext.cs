using Microsoft.EntityFrameworkCore;
using GestorEvaluaciones.Api.Models;

namespace GestorEvaluaciones.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Evaluacion> Evaluaciones { get; set; }
    public DbSet<Calificacion> Calificaciones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Evaluacion>()
            .HasOne(e => e.Curso)
            .WithMany(c => c.Evaluaciones)
            .HasForeignKey(e => e.CursoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Calificacion>()
            .HasOne(c => c.Estudiante)
            .WithMany(e => e.Calificaciones)
            .HasForeignKey(c => c.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Calificacion>()
            .HasOne(c => c.Evaluacion)
            .WithMany(e => e.Calificaciones)
            .HasForeignKey(c => c.EvaluacionId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evaluacion>()
            .Property(e => e.Ponderacion)
            .HasColumnType("decimal(5,2)");

        modelBuilder.Entity<Calificacion>()
            .Property(c => c.Nota)
            .HasColumnType("decimal(5,2)");
    }
}
