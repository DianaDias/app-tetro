using Microsoft.EntityFrameworkCore;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;
using TheatricalPlayersRefactoringKata.Infrastructure.Context;

namespace TheatricalPlayersRefactoringKata.Infrastructure.Repositores
{
    public class GenderRepository : IGenderRepository
    {
        private readonly IDbContextFactory<AikoContext> _aikoContext;

        public GenderRepository(IDbContextFactory<AikoContext> aikoContext)
        {
            _aikoContext = aikoContext;
        }

        public async Task<Gender> AddGender(Gender gender)
        {

            using var context = _aikoContext.CreateDbContext();

            context.Set<Gender>().Add(gender);

            await context.SaveChangesAsync();

            return gender;
        }
    }
}
