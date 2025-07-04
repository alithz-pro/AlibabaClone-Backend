using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.TransactionAggregates;
using AlibabaClone.Domain.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Aggregates.TransportationAggregates
{
    public class TicketOrder : Entity<Guid>
    {
        public Guid TransportationId { get; set; }
        public Guid BuyerId { get; set; }
        public Guid TransactionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public string SerialNumber { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public virtual Transportation Transportation { get; set; }
        public virtual Transaction Transaction { get; set; }
        public virtual Account Buyer { get; set; }
    }
}
