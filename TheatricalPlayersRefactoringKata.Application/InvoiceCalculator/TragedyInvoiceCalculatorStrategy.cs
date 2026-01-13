using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.InvoiceCalculator;
using TheatricalPlayersRefactoringKata.Application.Common.Util;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Enuns;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.InvoiceCalculator
{
    public class TragedyInvoiceCalculatorStrategy : IInvoiceCalculatorStrategy
    {
        public bool AppliesTo(GenderEnum gender) => gender is GenderEnum.Tragedy;

        public InformationValuesDto Calculate(Plays play, Performance performance)
        {
            var volumeCredits = 0;

            var lines = play.Lines;
            if (lines < 1000) lines = 1000;
            if (lines > 4000) lines = 4000;
            var thisAmount = lines * 10;

            if (performance.Audience > 300)
            {
                thisAmount += 1000 * (performance.Audience - 30);
            }

            // add volume credits
            volumeCredits += Math.Max(performance.Audience - 30, 0);

            InformationValuesDto informationValues = new()
            {
                ThisAmount = thisAmount,
                VolumeCredits = volumeCredits
            };

            return informationValues;
        }
    }
}
