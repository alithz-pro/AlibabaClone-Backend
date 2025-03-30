using AlibabaClone.Domain.Aggregates.TransportationAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.TransportationRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.TransportationServices
{
    public class TicketStatusRepository :
                 BaseRepository<AlibabaCloneDbContext, TicketStatus, short>,
                 ITicketStatusRepository
    {
        #region [ - Ctor - ]
        public TicketStatusRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}