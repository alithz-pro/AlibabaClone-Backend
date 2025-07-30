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
    public class CouponRepository :
                 BaseRepository<AlibabaCloneDbContext, Coupon, Guid>,
                 ICouponRepository
    {
        #region [ - Ctor - ]
        public CouponRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion


        #region [ - Methods - ]

        #region [ - getByCodeAsync(string code) - ]
        public async Task<Coupon?> getByCodeAsync(string code)
        {
            return await DbSet.FirstOrDefaultAsync(c => c.Code == code);
        }
        #endregion

        #region [ - GetTotalUsagesAsync(string code) - ]
        public async Task<int> GetTotalUsagesAsync(string code)
        {
            var coupon = await DbSet.Include(c => c.Transactions).FirstOrDefaultAsync(c => c.Code == code);
            if (coupon == null) return -1;
            return coupon.Transactions.Count();
        }
        #endregion

        #region [ - GetTotalUsagesByAccountAsync(string code, Guid accountId) - ]
        public async Task<int> GetTotalUsagesByAccountAsync(string code, Guid accountId)
        {
            var coupon = await DbSet.Include(c => c.Transactions).FirstOrDefaultAsync(c => c.Code == code);
            if (coupon == null) return -1;
            return coupon.Transactions.Where(c => c.AccountId == accountId).Count();
        }
        #endregion

        #endregion
    }
}