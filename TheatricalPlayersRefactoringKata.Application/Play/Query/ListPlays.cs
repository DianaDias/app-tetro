using MediatR;
using Shared.Util.Result;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;

namespace TheatricalPlayersRefactoringKata.Application.Query
{
    public class List
    {
        public class ListPlaysQuery : IRequest<Result<string>>
        {

            public class Handler : IRequestHandler<ListPlaysQuery, Result<string>>
            {
                private readonly IPlaysRepository _playsRepository;

                public Handler(IPlaysRepository playsRepository)
                {
                    _playsRepository = playsRepository;
                }
                public async Task<Result<string>> Handle(ListPlaysQuery request, CancellationToken cancellationToken)
                {
                    try
                    {
                        var plays = await _playsRepository.GetAll();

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
