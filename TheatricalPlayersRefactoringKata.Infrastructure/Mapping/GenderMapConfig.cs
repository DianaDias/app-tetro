using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Mapping
{
    public class GenderMapConfig
    {
        public static Action<EntityTypeBuilder<Gender>> ConfigureMap()
        {
            return entity =>
            {
                entity.ToTable("Gender");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).HasColumnName("Name");
                entity.Property(p => p.Description).HasColumnName("Description");
                entity.Property(p => p.CreatedAt).HasColumnName("CreatedAt");

            };
        }
    }
}
