using Microsoft.AspNetCore.Mvc;
using Sql_bankAPI7.Data;
using Sql_bankAPI7.InterfaceService;
using Microsoft.EntityFrameworkCore;
using Sql_bankAPI7.Models;
namespace Sql_bankAPI7.Repository
{
    public class TransactionRepo : ITransaction
    {
        private readonly ApplicationDbContext _context;
        public TransactionRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> CreateTransaction(Transactions transaction, CancellationToken cancellationToken)
        {
            var newTransaction = new Transactions
            {
                TR_Type = transaction.TR_Type,
                TR_Amt = transaction.TR_Amt,
                TR_Date = transaction.TR_Date,
                AC_ID = transaction.AC_ID,
                TR_CrDrType = transaction.TR_CrDrType,
                ModifiedBy = transaction.ModifiedBy,
                ModifiedDate = transaction.ModifiedDate,
                Ref_TranACC = transaction.Ref_TranACC,
                IsMailSend = transaction.IsMailSend,
                IsPdfGen = transaction.IsPdfGen,
                IsTranType = transaction.IsTranType,
                Remarks = transaction.Remarks
            };
           await _context.tbl_Transactions.AddAsync(newTransaction, cancellationToken);
            await _context.SaveChangesAsync();
            return await Task.FromResult<IActionResult>(new OkObjectResult(newTransaction));
        }

        public async Task<IActionResult> DeleteTransaction(long id, CancellationToken cancellationToken)
        {
            var transaction = await _context.tbl_Transactions.FindAsync(id, cancellationToken);

            if (transaction == null)
                return new NotFoundResult();

            _context.tbl_Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            return new OkResult();
        }

        public async Task<IActionResult> GetAllTransactions(CancellationToken cancellationToken)
        {
            var transactions = await _context.tbl_Transactions.ToListAsync(cancellationToken);

            return new OkObjectResult(transactions);
        }

        public async Task<IActionResult> GetTransactionById(long id, CancellationToken cancellationToken)
        {
            var transaction = await _context.tbl_Transactions.FindAsync(id, cancellationToken);

            if (transaction == null)
                return new NotFoundResult();

            return new OkObjectResult(transaction);
        }

        public async Task<IActionResult> UpdateTransaction(long id, Transactions transaction, CancellationToken cancellationToken)
        {
            var existingTransaction = await _context.tbl_Transactions.FindAsync(id, cancellationToken);

            if (existingTransaction == null)
                return new NotFoundResult();

            existingTransaction.TR_Type = transaction.TR_Type;
            existingTransaction.TR_Amt = transaction.TR_Amt;
            existingTransaction.TR_Date = transaction.TR_Date;
            existingTransaction.AC_ID = transaction.AC_ID;
            existingTransaction.TR_CrDrType = transaction.TR_CrDrType;
            existingTransaction.ModifiedBy = transaction.ModifiedBy;
            existingTransaction.ModifiedDate = transaction.ModifiedDate;
            existingTransaction.Ref_TranACC = transaction.Ref_TranACC;
            existingTransaction.IsMailSend = transaction.IsMailSend;
            existingTransaction.IsPdfGen = transaction.IsPdfGen;
            existingTransaction.IsTranType = transaction.IsTranType;
            existingTransaction.Remarks = transaction.Remarks;

            await _context.SaveChangesAsync();
            return new OkObjectResult(existingTransaction);
        }
    }
}
