using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.InvoiceCalculator;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Dto;
using TheatricalPlayersRefactoringKata.Application.Common.Util.Enuns;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Statemant.StatemantCalculate
{
    public class StatementCalculator : IStatementCalculator
    {
        private readonly IPlaysRepository _playsRepository;
        private readonly IPerformanceRepository _performanceRepository;
        private readonly IEnumerable<IInvoiceCalculatorStrategy> _invoiceCalculatorStrategies;

        public StatementCalculator(
            IPlaysRepository playsRepository,
            IPerformanceRepository performanceRepository,
            IEnumerable<IInvoiceCalculatorStrategy> invoiceCalculatorStrategies)
        {
            _playsRepository = playsRepository;
            _performanceRepository = performanceRepository;
            _invoiceCalculatorStrategies = invoiceCalculatorStrategies;
        }

        public async Task<(List<CalculateDto>, int, int)> CalculateAsync(Customer customer)
        {
            var plays = await _playsRepository.GetByCustomer(customer.Id);
            List<CalculateDto> list = new();
            var totalAmount = 0;
            var volumeCredits = 0;

            foreach (var play in plays)
            {
                var performances = await _performanceRepository.GetById(play.Id);

                foreach (var performance in performances)
                {
                    GenderEnum enumTrans = (GenderEnum)Enum.Parse(typeof(GenderEnum), play.Gender.Name);
                    var calculator = _invoiceCalculatorStrategies.First(x => x.AppliesTo(enumTrans));
                    var result = calculator.Calculate(play, performance);

                    var data = new CalculateDto
                    {
                        Customer = play.Customer.Name,
                        PlayName = play.PlayName,
                        Gender = play.Gender.Name,
                        Lines = play.Lines,
                        Audience = performance.Audience,
                        ThisAmount = result.ThisAmount,
                        VolumeCredits = result.VolumeCredits
                    };

                    totalAmount += result.ThisAmount;
                    volumeCredits += result.VolumeCredits;
                    list.Add(data);
                }
            }

            return (list, totalAmount, volumeCredits);
        }
    }

}
