using AlibabaClone.Domain.Aggregates.VehicleAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.VehicleRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.VehicleServices
{
    public class VehicleRepository :
                 BaseRepository<AlibabaCloneDbContext, Vehicle, Guid>,
                 IVehicleRepository
    {
        #region [ - Ctor - ]
        public VehicleRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}