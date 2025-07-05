using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories
{
    public interface IAccountRepository : IRepository<Account, Guid>
    {
        Task<Account> GetByPhoneNumberAsync(string phoneNumber);
        Task AddAccountRoleAsync(AccountRole accountRole);
        Task<Account> GetByEmailAsync(string email);
        Task<Account> GetProfileAsync(Guid accountId);
    }
}
