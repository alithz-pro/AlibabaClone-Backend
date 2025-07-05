using AlibabaClone.Domain.Aggregates.AccountAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountsRepositories
{
    public interface IBankAccountRepository : IRepository<BankAccount, Guid>
    {
        Task<BankAccount> GetByAccountIdAsync(Guid accountId);
    }
}
