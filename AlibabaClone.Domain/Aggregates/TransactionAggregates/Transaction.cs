using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Aggregates.TransactionAggregates
{
    public class Transaction : Framework.Base.Entity<Guid>
    {
        public Transaction() { }

        public short TransactionTypeId { get; set; }
        public Guid AccountId { get; set; }
        public Guid TicketOrderId { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public string SerialNumber { get; set; }
        public Guid? CouponId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Description { get; set; }

        public virtual Account Account { get; set; }
        public virtual Coupon? Coupon { get; set; }
        public virtual TicketOrder? TicketOrder { get; set; }
        public virtual TransactionType TransactionType { get; set; }
    }
}
