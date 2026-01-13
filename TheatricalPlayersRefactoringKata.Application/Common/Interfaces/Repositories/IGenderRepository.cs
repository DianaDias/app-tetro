using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories
{
    public interface IGenderRepository
    {
        Task<Gender> AddGender(Gender gender);
    }
}
