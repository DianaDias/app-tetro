using TheatricalPlayersRefactoringKata.Domain.Entities;
using Shared.Util.Result;
using MediatR;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;

namespace TheatricalPlayersRefactoringKata.Application.Play.Command
{
    public class InsertPlay
    {
        public class InsertPlayQuery : IRequest<Result<string>>
        {
            public int CustomerId { get; set; }
            public string PlayName { get; set; }
            public int Lines { get; set; }
            public int GenderId { get; set; }
        }

        public class Handler : IRequestHandler<InsertPlayQuery, Result<string>>
        {
            private readonly IPlaysRepository _playsRepository;

            public Handler(IPlaysRepository playsRepository)
            {
                _playsRepository = playsRepository;
            }

            public async Task<Result<string>> Handle(InsertPlayQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    if (string.IsNullOrEmpty(request.ToString()))
                        return Result.Fail<string>("unknown request");

                    Plays newPlay = new()
                    {
                        PlayName = request.PlayName,
                        CustomerId = request.CustomerId,
                        GenderId = request.GenderId,
                        Lines = request.Lines,
                        CreatedAt = DateTime.Now,
                    };

                    await _playsRepository.AddPlay(newPlay);

                    return Result.Ok("Play registrad");
                }
                catch (Exception ex)
                {
                    return Result.Fail<string>(ex.Message.ToString());
                }
            }
        }
    }
}
