using Microsoft.EntityFrameworkCore;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using TheatricalPlayersRefactoringKata.Infrastructure.Context;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Repositores
{
    public class PlaysRepository : IPlaysRepository
    {
        private readonly IDbContextFactory<AikoContext> _aikoContext;

        public PlaysRepository(IDbContextFactory<AikoContext> aikoContext)
        {
            _aikoContext = aikoContext;
        }

        public async Task<Plays> AddPlay(Plays play)
        {
            using var context = _aikoContext.CreateDbContext();

            context.Set<Plays>().Add(play);

            await context.SaveChangesAsync();

            return play;
        }
        
        public async Task<List<Plays>> GetAll()
        {
            using var context = _aikoContext.CreateDbContext();

            var play = await context
                              .Set<Plays>()
                              .Include(sc => sc.Gender)
                              .Include(c => c.Customer)
                              .ToListAsync();

            return play;
        } 
        
        public async Task<List<Plays>> GetByCustomer(int id)
        {
            using var context = _aikoContext.CreateDbContext();

            var play = await context
                              .Set<Plays>()
                              .Include(sc => sc.Gender)
                              .Include(c => c.Customer)
                              .Where(c => c.CustomerId == id)
                              .ToListAsync();

            return play;
        }
    }
}
