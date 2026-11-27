using MediatR;
using Sql_bankAPI7.Repository;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.DeleteAuth
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommande, bool>
    {
        private readonly IRepositoryAuth _repositoryAuth;
        public DeleteUserHandler(IRepositoryAuth repositoryAuth)
        {
            _repositoryAuth = repositoryAuth;
        }
        public async Task<bool> Handle(DeleteUserCommande request, CancellationToken cancellationToken)
        {
            var result = await _repositoryAuth.DeleteUserAsync(request.UserId);
            return result;
        }
    }
}
