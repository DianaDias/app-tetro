using System.Globalization;
using MediatR;
using Shared.Util.Result;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Statemant.StatemantExport;

namespace TheatricalPlayersRefactoringKata.Application.Query
{
    public class StatemantAtPrinter
    {
        public class StatementAtPrinterQuery : IRequest<Result<string>>
        {
            public string? CustomerName { get; set; }

        }
        public class Handler : IRequestHandler<StatementAtPrinterQuery, Result<string>>
        {
            private readonly ICustomerRepository _customerRepository;
            private readonly IStatementCalculator _statementCalculator;
            private readonly TextStatementExporter _exporter;

            public Handler(
                ICustomerRepository customerRepository,
                IStatementCalculator statementCalculator,
                TextStatementExporter exporter) // injetado
            {
                _customerRepository = customerRepository;
                _statementCalculator = statementCalculator;
                _exporter = exporter;
            }

            public async Task<Result<string>> Handle(StatementAtPrinterQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    var customer = await _customerRepository.GetByName(request.CustomerName!);

                    if (customer == null)
                        return Result.Fail<string>("Customer not exist");

                    var (list, totalAmount, volumeCredits) = await _statementCalculator.CalculateAsync(customer);

                    var output = _exporter.Export(list, customer.Name, totalAmount, volumeCredits);

                    return Result.Ok(output);
                }
                catch (Exception ex)
                {
                    return Result.Fail<string>(ex.Message);
                }
            }
        }
    }
}
