using MediatR;
using Sql_bankAPI7.Models;
using Sql_bankAPI7.Repository;

namespace Sql_bankAPI7.Features.CQRS.Auth.Queries.GetUserById
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQurey, User>
    {
        private readonly IRepositoryAuth _repositoryAuth;
        public GetUserByIdHandler(IRepositoryAuth repositoryAuth)
        {
            _repositoryAuth = repositoryAuth;
        }
        public async Task<User> Handle(GetUserByIdQurey request, CancellationToken cancellationToken)
        {
            var user = await _repositoryAuth.GetUserByIdAsync(request.UserId);
            return user;
        }
    } 
}
