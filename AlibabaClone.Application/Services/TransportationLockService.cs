using AlibabaClone.Application.Interfaces;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Application.Services
{
    public class TransportationLockService : ITransportationLockService
    {
        #region [ - Ctor - ]
        public TransportationLockService()
        {

        }
        #endregion


        #region [ - Field - ]
        private readonly ConcurrentDictionary<Guid, SemaphoreSlim> _locks = new();
        #endregion


        #region [ - Method - ]

        #region [ - AcuireLockAsync(Guid transportationId) - ]
        public async Task<IDisposable> AcquireLockAsync(Guid transportationId)
        {
            var semaphore = _locks.GetOrAdd(transportationId, new SemaphoreSlim(1, 1));
            await semaphore.WaitAsync();
            return new Releaser(() => semaphore.Release());
        }
        #endregion

        #endregion

        private class Releaser : IDisposable
        {
            private readonly Action _release;
            public Releaser(Action release) { _release = release; }
            public void Dispose() => _release();
        }
    }
}
