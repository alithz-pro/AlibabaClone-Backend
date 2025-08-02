using AlibabaClone.Domain.Aggregates.VehicleAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.VehicleRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.VehicleServices
{
    public class SeatRepository :
                 BaseRepository<AlibabaCloneDbContext, Seat, Guid>,
                 ISeatRepository
    {
        #region [ - Ctor - ]
        public SeatRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion

        #region [ - Method - ]

        #region [ - GetSeatsByVehicleId(Guid vehicleId) - ]
        public async Task<List<Seat>> GetSeatsByVehicleId(Guid vehicleId)
        {
            return await DbSet.Include(s => s.Vehicle)
                              .Include(s => s.Tickets).ThenInclude(t => t.Traveler)
                              .Where(s => s.VehicleId == vehicleId).ToListAsync();
        }
        #endregion

        #endregion
    }
}