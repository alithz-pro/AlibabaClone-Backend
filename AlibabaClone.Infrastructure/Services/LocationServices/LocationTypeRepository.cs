using AlibabaClone.Domain.Aggregates.LocationAggregates;
using AlibabaClone.Domain.Framework.Interfaces.Repositories.LocationRepositories;
using AlibabaClone.Infrastructure.Framework.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Services.LocationServices
{
    public class LocationTypeRepository :
                 BaseRepository<AlibabaCloneDbContext, LocationType, short>,
                 ILocationTypeRepository
    {
        #region [ - Ctor - ]
        public LocationTypeRepository(AlibabaCloneDbContext alibabaCloneDbContext) : base(alibabaCloneDbContext) { }
        #endregion
    }
}