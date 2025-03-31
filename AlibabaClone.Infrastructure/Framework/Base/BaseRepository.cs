using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Infrastructure.Framework.Base
{
    public class BaseRepository<K_DbContext, T_Entity, U_PrimaryKey> :
                 Domain.Framework.Interfaces.Repositories.IRepository<T_Entity, U_PrimaryKey>
                 where K_DbContext : DbContext
                 where T_Entity : class
    {
        #region [ - Ctor - ]
        public BaseRepository(K_DbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<T_Entity>();
        }
        #endregion

        #region [ - Props - ]
        public virtual K_DbContext DbContext { get; set; }
        public virtual DbSet<T_Entity> DbSet { get; set; }
        #endregion

        #region [ - Methods - ]

        #region [ - AddAsync(T_Entity entity) - ]
        public async Task AddAsync(T_Entity entity)
        {
            await DbSet.AddAsync(entity);
        }
        #endregion

        #region [ - GetAllAsync() - ]
        public async Task<IEnumerable<T_Entity>> GetAllAsync()
        {
            var entityList = DbSet.ToListAsync();
            return await entityList;
        }
        #endregion

        #region [ - GetByIdAsync(U_PrimaryKey id) - ]
        public async Task<T_Entity?> GetByIdAsync(U_PrimaryKey id)
        {
            return await DbSet.FindAsync(id);
        }
        #endregion

        #region [ - FindAsync(Expression<Func<T_Entity, bool>> predicate) - ]
        public async Task<IEnumerable<T_Entity>> FindAsync(Expression<Func<T_Entity, bool>> predicate)
        {
            return await DbSet.Where(predicate).ToListAsync();
        }
        #endregion

        #region [ - Update(T_Entity entity) - ]
        public void Update(T_Entity entity)
        {
            DbSet.Update(entity);
        }
        #endregion

        #region [ - Remove(T_Entity entity) - ]
        public void Remove(T_Entity entity)
        {
            DbSet.Remove(entity);
        }
        #endregion

        #endregion
    }
}
