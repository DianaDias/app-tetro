using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant
{
    public interface IStatementExporter
    {
        string Export(List<CalculateDto> calculations, string customerName, int totalAmount, int volumeCredits);
    }

}
