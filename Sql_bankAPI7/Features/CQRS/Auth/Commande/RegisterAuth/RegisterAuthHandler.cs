using MediatR;
using Sql_bankAPI7.Repository;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.RegisterAuth
{
    public class RegisterAuthHandler : IRequestHandler<RegisterAuthCommande, string>
    {
        private readonly IRepositoryAuth _repositoryAuth;
        public RegisterAuthHandler(IRepositoryAuth repositoryAuth)
        {
            _repositoryAuth = repositoryAuth;
        }
        public async Task<string> Handle(RegisterAuthCommande request, CancellationToken cancellationToken)
        {
            var result = await _repositoryAuth.RegistereAsync(request.Username, request.Password);
            return result;
        }
    }
}
