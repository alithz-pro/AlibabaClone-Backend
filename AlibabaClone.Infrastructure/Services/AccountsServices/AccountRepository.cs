using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.AccountRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using Microsoft.EntityFrameworkCore;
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

        #region [ - Methods - ]

        #region [ - AddAccountRoleAsync(AccountRole accountRole) - ]
        public async Task AddAccountRoleAsync(AccountRole accountRole)
        {
            await DbContext.AccountRoles.AddAsync(accountRole);
        }
        #endregion

        #region [ - GetByPhoneNumberAsync(string phoneNumber) - ]
        public async Task<Account> GetByPhoneNumberAsync(string phoneNumber)
        {
            var account = await DbContext.Accounts.Include(a => a.AccountRoles).ThenInclude(ar => ar.Role)
                .FirstOrDefaultAsync(a => a.PhoneNumber == phoneNumber);

            return account;
        }
        #endregion

        #region [ - GetProfileAsync(Guid accountId) - ]
        public async Task<Account> GetProfileAsync(Guid accountId)
        {
            var profile = await DbContext.Accounts
                .Include(a => a.BankAccount)
                .Include(a => a.Person)
                .FirstOrDefaultAsync(a => a.Id == accountId);

            return profile;
        }
        #endregion

        #region [ - GetByEmailAsync(string email) - ]
        public async Task<Account> GetByEmailAsync(string email)
        {
            return await DbContext.Accounts.FirstOrDefaultAsync(a => a.Email == email);
        }
        #endregion

        #endregion
    }
}
