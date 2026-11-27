using MediatR;
using Sql_bankAPI7.Repository;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.LoginAuth
{
    public class LoginAuthHandler : IRequestHandler<LoginAuthCommande, int>
    {
        private readonly IRepositoryAuth _repositoryAuth;
        public LoginAuthHandler(IRepositoryAuth repositoryAuth)
        {
            _repositoryAuth = repositoryAuth;
        }
        public async Task<int> Handle(LoginAuthCommande request, CancellationToken cancellationToken)
        {
            var result = await _repositoryAuth.LoginAsync(request.Username, request.Password);
            return result;
        }
    }
}
