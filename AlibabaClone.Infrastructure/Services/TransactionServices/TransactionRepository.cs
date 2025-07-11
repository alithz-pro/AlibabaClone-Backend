using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.TransactionServices
{
    public class TransactionRepository :
                 BaseRepository<AlibabaCloneDbContext, Transaction, Guid>,
                 ITransactionRepository
    {
        #region [ - Ctor - ]
        public TransactionRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion

        #region [ - Method - ]

        #region [ - GetTransactionsByAccountIdAsync(Guid accountId) - ]
        public async Task<List<Transaction>> GetTransactionsByAccountIdAsync(Guid accountId)
        {
            var transactions = await DbSet
                               .Include(t => t.TransactionType)
                               .Include(t => t.TicketOrder)
                               .Where(t => t.AccountId == accountId)
                               .ToListAsync();

            return transactions;
        }
        #endregion

        #endregion
    }
}
