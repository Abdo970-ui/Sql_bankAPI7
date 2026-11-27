using MediatR;
using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.Features.CQRS.Auth.Queries.GetUserById
{
    public class GetUserByIdQurey : IRequest<User>
    {
        public int UserId { get; set; }
    }
}
