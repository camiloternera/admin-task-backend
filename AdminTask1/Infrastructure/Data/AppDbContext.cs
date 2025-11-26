namespace AdminTask.Infrastructure.Data
{
    using AdminTask.Domain.Entities;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    ///     DB Context para la aplicacion Admin Task.
    /// </summary>
    /// <param name="options"> Opciones de configuracion del DbContext.</param>
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.ToTable("Tasks", t => t.HasComment("Tabla encargada de las tareas"));

                entity.HasKey(e => e.Id).HasName("PK__Tasks__3214EC07116B1F78");

                entity.HasIndex(e => e.Status, "IX_Tasks_Status");

                entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
                entity.Property(e => e.Description).HasMaxLength(600);
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(t => t.Status)
                    .HasConversion<byte>();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
