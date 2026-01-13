using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Mapping
{
    public class PerformanceMapConfig 
    {
        public static Action<EntityTypeBuilder<Performance>> ConfigureMap()
        {
            return entity =>
            {
                entity.ToTable("Performance");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PlayId).HasColumnName("PlayId");
                entity.Property(p => p.Audience).HasColumnName("Audience");
                entity.Property(p => p.CreatedAt).HasColumnName("CreatedAt");

            };
        }
    }
}
