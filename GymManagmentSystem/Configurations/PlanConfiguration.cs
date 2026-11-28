using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagmentSystem.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>

    {
        
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(T =>
            {
                T.HasCheckConstraint("DurationDays_Check", "DurationDays Between 1 AND 365");

            });
        }
    }
}
