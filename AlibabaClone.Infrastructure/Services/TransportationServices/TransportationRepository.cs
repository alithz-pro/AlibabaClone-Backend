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
    public class TransportationRepository :
                 BaseRepository<AlibabaCloneDbContext, Transportation, Guid>,
                 ITransportationRepository
    {
        #region [ - Ctor - ]
        public TransportationRepository
            (AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion

        #region [ - Methods - ]

        #region [ - SearchTransportationsAsync(short? vehicleTypeId, Guid? fromCityId, Guid? toCityId, DateTime? startDate, DateTime? endDate) - ]
        public async Task<IEnumerable<Transportation>> SearchTransportationsAsync
            (short? vehicleTypeId, Guid? fromCityId, Guid? toCityId, DateTime? startDate, DateTime? endDate)
        {
            var query = DbContext.Transportations
                .Include(t => t.Vehicle)
                .Include(t => t.FromLocation).ThenInclude(l => l.City)
                .Include(t => t.ToLocation).ThenInclude(l => l.City)
                .Include(t => t.Company)
                .AsQueryable();

            query = query.Where(x => vehicleTypeId == null || x.Vehicle.VehicleTypeId == vehicleTypeId.Value);
            query = query.Where(x => fromCityId == null || x.FromLocation.CityId == fromCityId.Value);
            query = query.Where(x => toCityId == null || x.ToLocation.CityId == toCityId.Value);
            query = query.Where(x => startDate == null || x.StartDateTime.Date == startDate.Value.Date);
            query = query.Where(x => endDate == null || (x.EndDateTime.HasValue && x.EndDateTime.Value == endDate.Value.Date));

            return await query.ToListAsync();
        }
        #endregion

        #endregion
    }
}