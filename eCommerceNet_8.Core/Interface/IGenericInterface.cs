
using eCommerceNet_8.core.Responses;
using System.Linq.Expressions;
namespace eCommerceNet_8.core.Interface
{
    public interface IGenericInterface<T> where T : class
    {
        Task<Response> CreateAsync(T entity);
        Task<Response> UpdateAsync(T entity);
        Task<Response> DeketeAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> FindByAsync(int id);
        Task<T> GetByAsync(Expression<Func<T, bool>> Predicate);
    }
}
