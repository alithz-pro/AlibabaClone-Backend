using AlibabaClone.Domain.Aggregates.CompanyAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.CompanyRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.CompanyServices
{
    public class CompanyRepository :
                 BaseRepository<AlibabaCloneDbContext, Company, Guid>,
                 ICompanyRepository
    {
        #region [ - Ctor - ]
        public CompanyRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}