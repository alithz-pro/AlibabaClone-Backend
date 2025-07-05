using AlibabaClone.Domain.Aggregates.AccountsAggregates;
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
    public class PersonRepository :
                 BaseRepository<AlibabaCloneDbContext, Person, Guid>,
                 IPersonRepository
    {
        #region [ - Ctor - ]
        public PersonRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion

        #region [ - Method - ]

        #region [ - GetAllByCreatorAccountIdAsync(Guid accountId) - ]
        public async Task<List<Person>> GetAllByCreatorAccountIdAsync(Guid accountId)
        {
            return await DbSet.Where(p => p.CreatorAccountId == accountId).ToListAsync();
        }
        #endregion

        #endregion
    }
}