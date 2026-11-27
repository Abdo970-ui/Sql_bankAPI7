using MediatR;

namespace Sql_bankAPI7.Features.CQRS.Auth.Commande.DeleteAuth
{
    public class DeleteUserCommande : IRequest<bool>
    {
        public int UserId { get; set; }
    }
}
