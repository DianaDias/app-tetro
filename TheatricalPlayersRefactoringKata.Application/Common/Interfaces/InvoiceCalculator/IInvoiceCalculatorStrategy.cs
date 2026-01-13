using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Enuns;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Common.Interfaces.InvoiceCalculator
{
    public interface IInvoiceCalculatorStrategy
    {
        public bool AppliesTo(GenderEnum gender);
        public InformationValuesDto Calculate(Plays play, Performance performance);
    }
}
