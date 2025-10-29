using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace PortalSolicitacaoOrcamentos.Domain.Interfaces.Repositories
{
    public interface IRepository<E, K>
    {
        Task Add(E entity);
        Task AddRange(List<E> entityList);
        Task Update(E entity);
        Task Update(E entity, bool saveChanges);
        Task UpdateRange(List<E> entityList);
        Task UpdateRange(List<E> entityList, bool saveChanges);
        Task Delete(E entity);
        Task Delete(E entity, bool saveChanges);
        Task DeleteRange(List<E> entityList);
        Task DeleteRange(Expression<Func<E, bool>> condition);
        Task DeleteRange(Expression<Func<E, bool>> condition, bool saveChanges);
        Task<E?> Get(K key);
        Task<int> Count(Expression<Func<E, bool>> condition);
        Task<E?> Get<TResult>(Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false);
        Task<List<E>> GetList(Expression<Func<E, bool>> condition);
        Task<List<E>> GetList<TResult>(Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false);
        Task<TResult?> GetField<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false);
        Task<List<TResult>> GetFieldList<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null, Expression<Func<E, TResult>>? order = null, bool desc = false);
        Task<TResult> Max<TResult>(Expression<Func<E, TResult?>> selector, Expression<Func<E, bool>>? condition = null) where TResult : struct;
        Task<List<E>> GetList<TResult>(Expression<Func<E, bool>> condition, Expression<Func<E, TResult>> selector);
        Task<E?> Get(Expression<Func<E, bool>>? condition = null);
        Task<TResult?> GetField<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null);
        Task<List<TResult>> GetFieldList<TResult>(Expression<Func<E, TResult>> selector, Expression<Func<E, bool>>? condition = null);
        Task<bool> Any(Expression<Func<E, bool>> condition);
        Task Add(E entity, bool saveChanges);
        Task AddRange(List<E> entityList, bool saveChanges);
        Task<int> SaveChanges();
        Task<decimal> Sum(Expression<Func<E, decimal>> selector, Expression<Func<E, bool>>? condition = null);
    }
}
