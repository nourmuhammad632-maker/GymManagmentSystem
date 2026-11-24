
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T>
        where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.HasIndex(x => x.Email)
                .IsUnique();

            builder.HasIndex(x => x.Phone)
                .IsUnique();

            builder.ComplexProperty(a => a.Adress);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "Email_FormatCheck",
                    "Email LIKE '_%@_%._%'"
                );

                t.HasCheckConstraint(
                    "Phone_FormatCheck",
                    "LEN(Phone) = 11 AND (Phone LIKE '010%' OR Phone LIKE '011%' OR Phone LIKE '012%' OR Phone LIKE '015%')"
                );
            });
        }
    }
}
