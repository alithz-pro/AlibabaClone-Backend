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
    public class TicketOrderRepository :
                 BaseRepository<AlibabaCloneDbContext, TicketOrder, Guid>,
                 ITicketOrderRepository
    {
        #region [ - Ctor - ]
        public TicketOrderRepository(AlibabaCloneDbContext dbContext) : base(dbContext)
        {
        }
        #endregion

        #region [ - Methods - ]

        #region [ - FindAndLoadAllDetails(Guid id) - ]
        public async Task<TicketOrder> FindAndLoadAllDetailsAsync(Guid id)
        {
            return await DbSet.Include(to => to.Transaction)
                              .Include(to => to.Transportation).ThenInclude(t => t.FromLocation).ThenInclude(l => l.City)
                              .Include(to => to.Transportation).ThenInclude(t => t.ToLocation).ThenInclude(l => l.City)
                              .Include(to => to.Tickets).ThenInclude(t => t.Traveler)
                              .Where(to => to.BuyerId == id).FirstOrDefaultAsync();
        }
        #endregion

        #region [ - GetAllByBuyerId(Guid buyerId) - ]
        public async Task<List<TicketOrder>> GetAllByBuyerId(Guid buyerId)
        {
            var list = await DbContext.TicketOrders
                              .Include(to => to.Transaction)
                              .Include(to => to.Transportation).ThenInclude(t => t.FromLocation)
                              .Include(to => to.Transportation).ThenInclude(t => t.ToLocation)
                              .Include(to => to.Transportation).ThenInclude(t => t.Company)
                              .Include(to => to.Transportation).ThenInclude(t => t.Vehicle)
                              .Where(to => to.BuyerId == buyerId).ToListAsync();
            return list;
        }
        #endregion

        #endregion
    }
}
