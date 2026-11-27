using MediatR;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.LoginAuth
{
    public class LoginAuthCommande : IRequest<int>
    {
        public string Username { get; set; }    
        public string Password { get; set; }
    }
}
