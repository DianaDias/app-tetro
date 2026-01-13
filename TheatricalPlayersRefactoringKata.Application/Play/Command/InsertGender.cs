using MediatR;
using Shared.Util.Result;
using TheatricalPlayersRefactoringKata.Application.Common.Interfaces.Repositories;
using TheatricalPlayersRefactoringKata.Domain.Entities;

namespace TheatricalPlayersRefactoringKata.Application.Play.Command
{
    public class InsertGender
    {
        public class InsertGenderQuery : IRequest<Result<string>>
        {
            public string Name { get; set; }
            public string Description { get; set; }
        }

        public class Handler : IRequestHandler<InsertGenderQuery, Result<string>>
        {
            private readonly IGenderRepository _genderRepository;

            public Handler(IGenderRepository genderRepository)
            {
                _genderRepository = genderRepository;
            }
            public async Task<Result<string>> Handle(InsertGenderQuery request, CancellationToken cancellationToken)
            {
                try
                {
                    if (string.IsNullOrEmpty(request.ToString()))
                        return Result.Fail<string>("unknown request");

                    Gender newGender = new()
                    {
                        Name = request.Name,
                        Description = request.Description,
                        CreatedAt = DateTime.Now,
                    };

                    await _genderRepository.AddGender(newGender);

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
