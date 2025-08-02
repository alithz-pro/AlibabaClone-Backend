using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface IPdfGenerator
    {
        byte[] GenerateTicketsPdf(TicketOrder ticketOrder);
    }
}
