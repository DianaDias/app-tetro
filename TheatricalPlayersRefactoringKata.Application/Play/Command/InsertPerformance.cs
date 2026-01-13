using Shared.Util.Result;
using MediatR;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Play.Command
{
    public class InsertPerformance
    {
        public class InsertPerformanceQuery : IRequest<Result<string>>
        {
            public int PlayId { get; set; }
            public int Audience { get; set; }
        }
        public class Handler : IRequestHandler<InsertPerformanceQuery, Result<string>>
        {
            private readonly IPerformanceRepository _performanceRepository;

            public Handler(IPerformanceRepository performanceRepository)
            {
                _performanceRepository = performanceRepository;
            }
            public async Task<Result<string>> Handle(InsertPerformanceQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    if (string.IsNullOrEmpty(request.ToString()))
                        return Result.Fail<string>("unknown request");

                    Performance newPerformance = new()
                    {
                        PlayId = request.PlayId,
                        Audience = request.Audience,
                        CreatedAt = DateTime.Now,
                    };

                    await _performanceRepository.AddPerformance(newPerformance);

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
