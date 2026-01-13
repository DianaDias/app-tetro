using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant
{
    public interface IStatementCalculator
    {
        Task<(List<CalculateDto> Calculations, int TotalAmount, int VolumeCredits)> CalculateAsync(Customer customer);
    }
}
