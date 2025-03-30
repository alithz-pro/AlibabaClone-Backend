using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.AccountsServices
{
    public class AccountRoleRepository :
                 BaseRepository<AlibabaCloneDbContext, AccountRole, Guid>,
                 IAccountRoleRepository
    {
        #region [ - Ctor - ]
        public AccountRoleRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}