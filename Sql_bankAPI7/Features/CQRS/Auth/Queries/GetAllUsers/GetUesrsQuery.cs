using MediatR;
using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.Features.CQRS.Auth.Queries.GetAllUsers
{
    public class GetUesrsQuery : IRequest<IEnumerable<User>>
    {
    }
}
