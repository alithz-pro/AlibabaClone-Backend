using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransactionRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.TransactionServices
{
    public class TransactionTypeRepository :
                 BaseRepository<AlibabaCloneDbContext, TransactionType, short>,
                 ITransactionTypeRepository
    {
        #region [ - Ctor - ]
        public TransactionTypeRepository(AlibabaCloneDbContext dbContext) : base(dbContext)
        {
        }
        #endregion
    }
}
