using AlibabaClone.Domain.Aggregates.AccountsAggregates;
using AlibabaClone.Domain.Aggregates.VehicleAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Aggregates.TransportationAggregates
{
    public class Ticket : Framework.Base.Entity<Guid>
    {
        public Ticket() {   }

        public Guid TicketOrderId { get; set; }
        public Guid SeatId { get; set; }
        public Guid TravelerId { get; set; }
        public Guid? CompanionId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? CanceledAt { get; set; }
        public short TicketStatusId { get; set; }
        public string SerialNumber { get; set; }
        public string? Description { get; set; }

        public virtual TicketOrder Transportation { get; set; }
        public virtual Seat Seat { get; set; }
        public virtual Person Traveler { get; set; }
        public virtual Person? Companion { get; set; }
        public virtual TicketStatus TicketStatus { get; set; }
    }
}
