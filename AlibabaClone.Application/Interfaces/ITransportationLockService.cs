using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Interfaces
{
    public interface ITransportationLockService
    {
        Task<IDisposable> AcquireLockAsync(Guid transportationId);
    }
}
