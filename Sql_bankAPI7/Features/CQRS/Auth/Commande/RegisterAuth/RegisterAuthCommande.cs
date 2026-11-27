using MediatR;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.RegisterAuth
{
    public class RegisterAuthCommande : IRequest<string>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
