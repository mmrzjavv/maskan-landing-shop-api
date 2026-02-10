using System.Linq.Expressions;
using Landing.Domain.Entities.Base;
namespace Landing.Domain.Interfaces.Repositories
{
    public interface IUnitOfWork
    {
        Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate, bool? disableTracking = true, bool isFirst = true) where T : BaseEntity;
        Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate, string? includeString = null, bool disableTracking = true, bool isFirst = true) where T : BaseEntity;
        Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate, List<Expression<Func<T, object>>>? includes = null, bool disableTracking = true, bool isFirst = true) where T : BaseEntity;
        Task<T?> GetWithIncludesAsync<T>(
            Expression<Func<T, bool>> predicate,
            bool disableTracking = true,
            bool isFirst = true
        ) where T : BaseEntity;
        Task<List<T>> GetAllByPeridicateAsync<T>(
            Expression<Func<T, bool>>? predicate = null,
            List<Expression<Func<T, object>>>? includes = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true
        ) where T : BaseEntity;
        Task<List<T>> GetPagedListAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            bool join = false
        ) where T : BaseEntity;
        Task<List<T>> GetPagedListWithDatesAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            bool join = false
        ) where T : BaseEntity;
        Task<List<T>> GetJoinedPagedListAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            Expression<Func<T, object>>? includeNavigationProperty = null
        ) where T : BaseEntity;
        Task<int> CountAsync<T>(
            Expression<Func<T, bool>>? predicate = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        ) where T : BaseEntity;
        Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>> predicate,
            List<Expression<Func<T, object>>>? includes = null, string? orderBy = null, bool orderByDescending = true,
            bool disableTracking = true) where T : BaseEntity;
        Task<List<T>> GetAllAsync<T>(List<Expression<Func<T, object>>>? includes = null, string? orderBy = null, bool orderByDescending = true, bool disableTracking = true) where T : BaseEntity;
        Task<int> CountAsync<T>(Expression<Func<T, bool>>? predicate = null) where T : BaseEntity;
        Task<bool> ExistsAsync<T>(Expression<Func<T, bool>> predicate) where T : BaseEntity;
        Task<bool> CreateAsync<T>(T model) where T : BaseEntity;
        Task<bool> CreateRangeAsync<T>(IEnumerable<T> entities) where T : BaseEntity;
        Task<bool> BulkInsertAsync<T>(IEnumerable<T> entities) where T : BaseEntity;
        Task<bool> UpdateAsync<T>(T model) where T : BaseEntity;
        Task<bool> UpdateRangeAsync<T>(IEnumerable<T> entities) where T : BaseEntity;
        Task<bool> DeleteAsync<T>(Guid id) where T : BaseEntity;
        Task<bool> DeleteRangeAsync<T>(Expression<Func<T, bool>> predicate) where T : BaseEntity;
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
        Task<int> SaveChangesAsync();
    }
}