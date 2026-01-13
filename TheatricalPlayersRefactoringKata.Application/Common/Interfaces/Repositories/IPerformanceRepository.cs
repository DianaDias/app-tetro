using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories
{
    public interface IPerformanceRepository
    {
        Task<Performance> AddPerformance(Performance performance);
        Task<List<Performance>> GetById(int playId);
    }
}
