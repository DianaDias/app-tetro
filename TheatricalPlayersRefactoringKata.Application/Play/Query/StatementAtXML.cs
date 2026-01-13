using MediatR;
using Microsoft.AspNetCore.Hosting.Server;
using Shared.Util.Result;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Statemant;
using TheatricalPlayersRefactoringKata.Application.Statemant.StatemantExport;


namespace TheatricalPlayersRefactoringKata.Application.Query
{
    public class StatemantAtXML
    {
        public class StatementAtXMLQuery : IRequest<Result<string>>
        {
            public string? CustomerName { get; set; }

        }
        public class StatementAtXmlHandler : IRequestHandler<StatementAtXMLQuery, Result<string>>
        {
            private readonly ICustomerRepository _customerRepository;
            private readonly IStatementCalculator _statementCalculator;
            private readonly XmlStatementExporter _exporter;

            public StatementAtXmlHandler(
                ICustomerRepository customerRepository,
                IStatementCalculator statementCalculator,
                XmlStatementExporter exporter) // injetado
            {
                _customerRepository = customerRepository;
                _statementCalculator = statementCalculator;
                _exporter = exporter;
            }

            public async Task<Result<string>> Handle(StatementAtXMLQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    var customer = await _customerRepository.GetByName(request.CustomerName!);

                    if (customer == null)
                        return Result.Fail<string>("Customer not exist");

                    var (list, totalAmount, volumeCredits) = await _statementCalculator.CalculateAsync(customer);
                    var ou = list;
                    var oojfsjfu = list;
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
