using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Mapping
{
    public class CustomerMapConfig
    {
        public static Action<EntityTypeBuilder<Customer>> ConfigureMap()
        {
            return entity =>
            {
                entity.ToTable("Customer");
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Name).HasColumnName("Name");
                entity.Property(p => p.Email).HasColumnName("Email");
                entity.Property(p => p.CreatedAt).HasColumnName("CreatedAt");

            };
        }
    }
}
