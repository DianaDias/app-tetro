using Microsoft.EntityFrameworkCore;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using TheatricalPlayersRefactoringKata.Infrastructure.Context;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Repositores
{
    public class PerformanceRepository : IPerformanceRepository
    {
        private readonly IDbContextFactory<AikoContext> _aikoContext;

        public PerformanceRepository(IDbContextFactory<AikoContext> aikoContext)
        {
            _aikoContext = aikoContext;
        }

        public async Task<Performance> AddPerformance(Performance performance)
        {
            using var context = _aikoContext.CreateDbContext();

            context.Set<Performance>().Add(performance);

            await context.SaveChangesAsync();

            return performance;
        }

        public async Task<List<Performance>> GetById(int playId)
        {
            using var context = _aikoContext.CreateDbContext();

            var play = await context
                              .Set<Performance>()
                              .Where(c => c.Id == playId)
                              .ToListAsync();

            return play!;
        }
    }
}
