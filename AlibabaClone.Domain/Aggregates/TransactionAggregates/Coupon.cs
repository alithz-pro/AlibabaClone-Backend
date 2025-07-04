using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Aggregates.TransactionAggregates
{
    public class Coupon : Framework.Base.Entity<Guid>
    {
        public Coupon() {    }

        public string Code { get; set; }
        public decimal? DiscountPercentage { get; set; }
        public decimal MaxDiscountAmount { get; set; }
        public decimal MinBaseAmount { get; set; }
        public string? Description { get; set; }
        public int MaxUsages { get; set; }
        public int MaxUsagesPerAccount { get; set; }
        public DateTime ExpiryDate { get; set; }
        public Guid? AccountId { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Transaction> Transactions { get; set; }
        public virtual AccountsAggregates.Account? Account { get; set; }

        public bool IsExpired() => ExpiryDate < DateTime.UtcNow;
    }
}
