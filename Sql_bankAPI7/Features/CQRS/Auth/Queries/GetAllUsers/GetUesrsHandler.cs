using MediatR;
using Sql_bankAPI7.Models;
using Sql_bankAPI7.Repository;

namespace Sql_bankAPI7.Features.CQRS.Auth.Queries.GetAllUsers
{
    public class GetUesrsHandler : IRequestHandler<GetUesrsQuery, IEnumerable<User>>
    {
        private readonly IRepositoryAuth _repositoryAuth;
        public GetUesrsHandler(IRepositoryAuth repositoryAuth)
        {
            _repositoryAuth = repositoryAuth;
        }
        public async Task<IEnumerable<User>> Handle(GetUesrsQuery request, CancellationToken cancellationToken)
        {
            var result = await _repositoryAuth.GetAllUsersAsync();
            return result;
        }
    }
}
