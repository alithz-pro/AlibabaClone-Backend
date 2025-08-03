using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.TransportationServices
{
    public class TicketRepository :
                 BaseRepository<AlibabaCloneDbContext, Ticket, Guid>,
                 ITicketRepository
    {
        #region [ - Ctor - ]
        public TicketRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion

        #region [ - Method - ]

        #region [ - GetAllTicketsByTicketOrderId(Guid ticketOrderId) - ]
        public async Task<List<Ticket>> GetAllTicketsByTicketOrderId(Guid ticketOrderId)
        {
            var list = await DbContext.Tickets
                    .Include(x => x.Traveler)
                    .Include(x => x.TicketStatus)
                    .Include(x => x.Companion)
                    .Include(x => x.Seat)
                    .Include(x => x.TicketOrder)
                    .Where(x => x.TicketOrderId == ticketOrderId).ToListAsync();

            return list;
        }
        #endregion

        #endregion
    }
}