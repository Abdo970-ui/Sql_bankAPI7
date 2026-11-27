using Microsoft.AspNetCore.Mvc;
using Sql_bankAPI7.Models;

namespace Sql_bankAPI7.InterfaceService
{
    public interface ITransaction
    {
       Task<IActionResult> GetAllTransactions(CancellationToken cancellationToken);
       Task<IActionResult> GetTransactionById(long id, CancellationToken cancellationToken);
       Task<IActionResult> CreateTransaction(Transactions transaction, CancellationToken cancellationToken);
       Task<IActionResult> UpdateTransaction(long id, Transactions transaction, CancellationToken cancellationToken);
       Task<IActionResult> DeleteTransaction(long id, CancellationToken cancellationToken);
    }
}
