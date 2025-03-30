using AlibabaClone.Domain.Framework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Framework.Base
{
    public class UnitOfWork : IUnitOfWork
    {
        public UnitOfWork(AlibabaCloneDbContext context)
        {
            _context = context;
        }

        private readonly AlibabaCloneDbContext _context;

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
