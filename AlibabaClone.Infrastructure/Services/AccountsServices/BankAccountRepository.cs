using AlibabaClone.Domain.Aggregates.AccountAggregates;
using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountsRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.AccountsServices
{
    public class BankAccountRepository :
                 BaseRepository<AlibabaCloneDbContext, BankAccount, Guid>,
                 IBankAccountRepository
    {
        #region [ - Ctor - ]
        public BankAccountRepository(AlibabaCloneDbContext dbContext) : base(dbContext)
        {
        }
        #endregion

        #region [ - Methods - ]
        public async Task<BankAccount> GetByAccountIdAsync(Guid accountId)
        {
            return await DbSet.FirstOrDefaultAsync(ba => ba.AccountId == accountId);
        }
        #endregion
    }
}
