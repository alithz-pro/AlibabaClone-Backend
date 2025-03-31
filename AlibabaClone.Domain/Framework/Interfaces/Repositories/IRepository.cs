using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AlibabaClone.Domain.Framework.Interfaces.Repositories
{
    public interface IRepository<T_Entity, U_PrimaryKey> where T_Entity : class
    {
        Task AddAsync(T_Entity entity);
        Task<IEnumerable<T_Entity>> GetAllAsync();
        Task<T_Entity?> GetByIdAsync(U_PrimaryKey id);
        Task<IEnumerable<T_Entity>> FindAsync(Expression<Func<T_Entity, bool>> predicate);
        void Update(T_Entity entity);
        void Remove(T_Entity entity);
    }
}
