using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.AccountsServices
{
    public class AccountRepository :
                 BaseRepository<AlibabaCloneDbContext, Account, Guid>,
                 IAccountRepository
    {
        #region [ - Ctor - ]
        public AccountRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}
