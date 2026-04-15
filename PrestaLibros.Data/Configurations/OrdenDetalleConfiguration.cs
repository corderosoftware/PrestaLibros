using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    public class OrdenDetalleConfiguration : IEntityTypeConfiguration<OrdenDetalle>
    {
        public void Configure(EntityTypeBuilder<OrdenDetalle> builder)
        {
            builder.ToTable("OrdenDetalles");
            builder.HasKey(d => d.Id);

            builder.Property(d => d.Id).ValueGeneratedOnAdd();
            builder.Property(d => d.Cantidad).IsRequired();
            builder.Property(d => d.PrecioUnitario).IsRequired().HasColumnType("decimal(18,2)");

            builder.HasOne(d => d.Libro)
                .WithMany()
                .HasForeignKey(d => d.LibroId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
