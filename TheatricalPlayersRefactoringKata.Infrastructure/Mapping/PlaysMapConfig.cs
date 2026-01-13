using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Mapping
{
    public class PlaysMapConfig
    {
        public static Action<EntityTypeBuilder<Plays>> ConfigureMap()
        {
            return entity =>
            {
                entity.ToTable("Plays");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.PlayName).HasColumnName("PlayName");
                entity.Property(p => p.Lines).HasColumnName("Lines");
                entity.Property(p => p.CreatedAt).HasColumnName("CreatedAt");

                entity.HasOne(p => p.Gender)
                       .WithMany(p => p.Plays)
                       .HasForeignKey(p => p.GenderId);
                
                entity.HasOne(p => p.Customer)
                       .WithMany(p => p.Plays)
                       .HasForeignKey(p => p.CustomerId);
            };
        }
    }
}
