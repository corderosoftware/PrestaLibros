using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    public class CarritoItemConfiguration : IEntityTypeConfiguration<CarritoItem>
    {
        public void Configure(EntityTypeBuilder<CarritoItem> builder)
        {
            builder.ToTable("CarritoItems");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Id).ValueGeneratedOnAdd();
            builder.Property(c => c.UsuarioId).IsRequired().HasMaxLength(450);
            builder.Property(c => c.Cantidad).IsRequired();
            builder.Property(c => c.FechaAgregado).IsRequired();

            builder.HasOne(c => c.Usuario)
                .WithMany()
                .HasForeignKey(c => c.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.Libro)
                .WithMany()
                .HasForeignKey(c => c.LibroId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.UsuarioId);
        }
    }
}
