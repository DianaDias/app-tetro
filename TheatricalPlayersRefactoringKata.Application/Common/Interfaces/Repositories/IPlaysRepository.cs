using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories
{
    public interface IPlaysRepository
    {
        Task<List<Plays>> GetAll();
        Task<List<Plays>> GetByCustomer(int customerId);
        Task<Plays> AddPlay(Plays play);
    }
}
