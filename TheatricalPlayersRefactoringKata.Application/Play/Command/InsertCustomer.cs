using MediatR;
using Shared.Util.Result;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Play.Command
{
    public class InsertCustomer
    {
        public class InsertCustomerQuery : IRequest<Result<string>>
        {
            public string Name { get; set; }
            public string Email { get; set; }

            public class Handler : IRequestHandler<InsertCustomerQuery, Result<string>>
            {
                private readonly ICustomerRepository _customerRepository;

                public Handler(ICustomerRepository customerRepository)
                {
                    _customerRepository = customerRepository;
                }
                public async Task<Result<string>> Handle(InsertCustomerQuery request, CancellationToken cancellationToken)
                {
                    try
                    {
                        if (string.IsNullOrEmpty(request.ToString()))
                            return Result.Fail<string>("unknown request");

                        Customer newCustomer = new()
                        {
                            Name = request.Name,
                            Email = request.Email,
                            CreatedAt = DateTime.Now,
                        };

                        await _customerRepository.AddCustomer(newCustomer);

                        return Result.Ok("");
                    }
                    catch (Exception ex)
                    {
                        return Result.Fail<string>(ex.Message.ToString());
                    }
                }
            }
        }
    }
}
