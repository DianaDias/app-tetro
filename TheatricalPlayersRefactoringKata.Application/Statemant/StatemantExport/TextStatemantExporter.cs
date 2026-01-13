using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Common.Util.CreateRelatory;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;

namespace TheatricalPlayersRefactoringKata.Application.Statemant.StatemantExport
{
    public class TextStatementExporter : IStatementExporter
    {
        public string Export(List<CalculateDto> calculations, string customerName, int totalAmount, int volumeCredits)
        {
            return CreatedAt.CreatedText(calculations, customerName, totalAmount, volumeCredits);
        }
    }
}
