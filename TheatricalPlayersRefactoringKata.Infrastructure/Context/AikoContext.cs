using Microsoft.EntityFrameworkCore;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Context;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using TheatricalPlayersRefactoringKata.Infrastructure.Mapping;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Context
{
    public class AikoContext : DbContext, IAikoContext
    {
        public AikoContext(DbContextOptions<AikoContext> options) : base(options)
        {
            this.ChangeTracker.LazyLoadingEnabled = false;
        }

        public DbSet<Plays>? Plays { get; set; }
        public DbSet<Customer>? Customer { get; set; }
        public DbSet<Gender>? Gender { get; set; }
        public DbSet<Performance>? Performance { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity(PlaysMapConfig.ConfigureMap());
            modelBuilder.Entity(CustomerMapConfig.ConfigureMap());
            modelBuilder.Entity(GenderMapConfig.ConfigureMap());
            modelBuilder.Entity(PerformanceMapConfig.ConfigureMap());

            base.OnModelCreating(modelBuilder);
        }

        public async Task Save()
        {
            await base.SaveChangesAsync();
        }
    }
}
