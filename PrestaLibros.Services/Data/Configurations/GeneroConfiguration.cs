using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Genero.
    /// Define el mapeo a tabla, restricciones, relaciones y propiedades.
    /// </summary>
    public class GeneroConfiguration : IEntityTypeConfiguration<Genero>
    {
        public void Configure(EntityTypeBuilder<Genero> builder)
        {
            // Mapeo a tabla
            builder.ToTable("Generos");

            // Clave primaria
            builder.HasKey(g => g.Id);

            // Propiedades
            builder.Property(g => g.Id)
                .ValueGeneratedOnAdd();

            builder.Property(g => g.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.Descripcion)
                .IsRequired()
                .HasMaxLength(500);

            // Índice para búsquedas por nombre
            builder.HasIndex(g => g.Nombre)
                .IsUnique();
        }
    }
}
