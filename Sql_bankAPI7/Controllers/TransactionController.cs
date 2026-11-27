using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sql_bankAPI7.InterfaceService;

namespace Sql_bankAPI7.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly ITransaction _tran;

        public TransactionController(ITransaction tran)
        {
            _tran = tran;
        }
        [HttpGet("GetAllTransactions")]
        public async Task<IActionResult> GetAllTransactions(CancellationToken cancellationToken)
        {
            var result = await _tran.GetAllTransactions(cancellationToken);
            return (result) ?? NotFound();
        }
        [HttpGet("GetTransactionById/{id}")]
        public async Task<IActionResult> GetTransactionById(long id, CancellationToken cancellationToken)
        {
            return await _tran.GetTransactionById(id, cancellationToken);
            
        }
        [HttpPost("CreateTransaction")]
        public async Task<IActionResult> CreateTransaction([FromBody] Sql_bankAPI7.Models.Transactions transaction, CancellationToken cancellationToken)
        {
            if (transaction == null)
            {
                return BadRequest("Transaction data is null.");
            }
            var result = await _tran.CreateTransaction(transaction, cancellationToken);
            return result;
        }
        [HttpPut("UpdateTransaction/{id}")]
        public async Task<IActionResult> UpdateTransaction(long id, [FromBody] Sql_bankAPI7.Models.Transactions transaction, CancellationToken cancellationToken)
        {
            if (transaction == null)
            {
                return BadRequest("Transaction data is null.");
            }
            var result = await _tran.UpdateTransaction(id, transaction, cancellationToken);
            return result;
        }
        [HttpDelete("DeleteTransaction/{id}")]
        public async Task<IActionResult> DeleteTransaction(long id, CancellationToken cancellationToken)
        {
            var result = await _tran.DeleteTransaction(id, cancellationToken);
            return result;
        }
    }
}
