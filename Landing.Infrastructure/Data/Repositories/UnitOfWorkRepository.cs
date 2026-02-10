using System.Linq.Expressions;
using Landing.Domain.Entities.Base;
using Landing.Domain.Interfaces.Repositories;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Landing.Infrastructure.Data.Repositories
{
    public class UnitOfWorkRepository : IUnitOfWork
    {
        private readonly LandingContext _context;
        private IDbContextTransaction _transaction;
        public UnitOfWorkRepository(LandingContext context)
        {
            _context = context;
        }
        private DbSet<T> GetDbSet<T>() where T : class
        {
            return _context.Set<T>();
        }
        public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate, bool? disableTracking = true,
            bool isFirst = true) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking ?? true)
            {
                query = query.AsNoTracking();
            }
            query = query.OrderByDescending(x => x.CreateDate);
            return isFirst ? await query.FirstOrDefaultAsync(predicate) : await query.SingleOrDefaultAsync(predicate);
        }
        public async Task<T?> GetWithIncludesAsync<T>(
            Expression<Func<T, bool>> predicate,
            bool disableTracking = true,
            bool isFirst = true
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            var navigationProperties = GetNavigationProperties<T>();
            query = navigationProperties.Aggregate(query,
                (current, navigationProperty) => current.Include(navigationProperty));
            // Use split query when loading multiple collections to avoid Cartesian explosion
            if (navigationProperties.Count > 1)
            {
                query = query.AsSplitQuery();
            }
            query = query.OrderByDescending(x => x.CreateDate);
            return isFirst
                ? await query.FirstOrDefaultAsync(predicate)
                : await query.SingleOrDefaultAsync(predicate);
        }
        public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate, string? includeString = null,
            bool disableTracking = true, bool isFirst = true) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (!string.IsNullOrEmpty(includeString))
            {
                query = query.Include(includeString);
            }
            query = query.OrderByDescending(x => x.CreateDate);
            return isFirst ? await query.FirstOrDefaultAsync(predicate) : await query.SingleOrDefaultAsync(predicate);
        }
        public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate,
            List<Expression<Func<T, object>>>? includes = null, bool disableTracking = true, bool isFirst = true)
            where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (includes != null)
            {
                query = includes.Aggregate(query, (current, include) => current.Include(include));
            }
            query = query.OrderByDescending(x => x.CreateDate);
            return isFirst ? await query.FirstOrDefaultAsync(predicate) : await query.SingleOrDefaultAsync(predicate);
        }
        public async Task<List<T>> GetPagedListAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            bool join = false
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (join)
            {
                var navigationProperties = GetNavigationProperties<T>();
                foreach (var navigationProperty in navigationProperties)
                {
                    query = query.Include(navigationProperty);
                }
                // Use split query when loading multiple collections to avoid Cartesian explosion
                if (navigationProperties.Count > 1)
                {
                    query = query.AsSplitQuery();
                }
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            else
            {
                query = query.OrderByDescending(x => x.CreateDate);
            }
            query = query.Skip(skip).Take(take);
            return await query.ToListAsync();
        }
        public async Task<List<T>> GetPagedListWithDatesAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            DateTime? startDate = null,
            DateTime? endDate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            bool join = false
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (startDate != null)
            {
                query = query.Where(x => x.CreateDate >= startDate);
            }
            if (endDate != null)
            {
                query = query.Where(x => x.CreateDate <= endDate);
            }
            if (join)
            {
                var navigationProperties = GetNavigationProperties<T>();
                foreach (var navigationProperty in navigationProperties)
                {
                    query = query.Include(navigationProperty);
                }
                // Use split query when loading multiple collections to avoid Cartesian explosion
                if (navigationProperties.Count > 1)
                {
                    query = query.AsSplitQuery();
                }
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            else
            {
                query = query.OrderByDescending(x => x.CreateDate);
            }
            query = query.Skip(skip).Take(take);
            return await query.ToListAsync();
        }
        private List<string> GetNavigationProperties<T>() where T : class
        {
            var entityType = _context.Model.FindEntityType(typeof(T));
            if (entityType == null)
            {
                throw new InvalidOperationException(
                    $"Entity type '{typeof(T).Name}' is not recognized by the DbContext.");
            }
            return entityType.GetNavigations()
                .Select(navigation => navigation.Name)
                .ToList();
        }
        public async Task<List<T>> GetAllAsync<T>(List<Expression<Func<T, object>>>? includes = null,
            string? orderBy = null, bool orderByDescending = true, bool disableTracking = true) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (includes != null)
            {
                query = includes.Aggregate(query, (current, include) => current.Include(include));
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            if (orderByDescending)
            {
                query = query.OrderByDescending(x => x.CreateDate);
            }
            return await query.ToListAsync();
        }
        public async Task<List<T>> GetAllAsync<T>(Expression<Func<T, bool>> predicate,
            List<Expression<Func<T, object>>>? includes = null, string? orderBy = null, bool orderByDescending = true,
            bool disableTracking = true) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            query = query.Where(predicate);
            if (includes != null)
            {
                query = includes.Aggregate(query, (current, include) => current.Include(include));
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            if (orderByDescending)
            {
                query = query.OrderByDescending(x =>
                    EF.Property<DateTime>(x,
                        "CreateDate"));
            }
            return await query.ToListAsync();
        }
        public async Task<int> CountAsync<T>(Expression<Func<T, bool>>? predicate = null) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            return predicate != null ? await dbSet.CountAsync(predicate) : await dbSet.CountAsync();
        }
        public async Task<int> CountAsync<T>(
            Expression<Func<T, bool>>? predicate = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (startDate != null)
            {
                query = query.Where(x => x.CreateDate >= startDate);
            }
            if (endDate != null)
            {
                query = query.Where(x => x.CreateDate <= endDate);
            }
            return await query.CountAsync();
        }
        public async Task<bool> ExistsAsync<T>(Expression<Func<T, bool>> predicate) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            return await dbSet.AnyAsync(predicate);
        }
        public async Task<List<T>> GetAllByPeridicateAsync<T>(
            Expression<Func<T, bool>>? predicate = null,
            List<Expression<Func<T, object>>>? includes = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (includes != null)
            {
                query = includes.Aggregate(query, (current, include) => current.Include(include));
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            else
            {
                query = query.OrderByDescending(x => x.CreateDate);
            }
            return await query.ToListAsync();
        }
        public async Task<bool> CreateAsync<T>(T model) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            model.CreateDate = DateTime.UtcNow;
            await dbSet.AddAsync(model);
            var success = await _context.SaveChangesAsync() > 0;
            return success;
        }
        public async Task<bool> CreateRangeAsync<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var baseEntities = entities.ToList();
            foreach (var entity in baseEntities)
            {
                entity.CreateDate = DateTime.UtcNow;
            }
            await dbSet.AddRangeAsync(baseEntities);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> BulkInsertAsync<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var baseEntities = entities.ToList();
            foreach (var entity in baseEntities)
            {
                entity.CreateDate = DateTime.UtcNow;
            }
            await dbSet.AddRangeAsync(baseEntities);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> UpdateAsync<T>(T model) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var existingEntity = await dbSet.FindAsync(model.GetType().GetProperty("Id")?.GetValue(model));
            if (existingEntity == null)
            {
                return false;
            }
            model.CreateDate = existingEntity.CreateDate;
            model.ModifyDate = DateTime.UtcNow;
            _context.Entry(existingEntity).CurrentValues.SetValues(model);
            var success = await _context.SaveChangesAsync() > 0;
            return success;
        }
        public async Task<bool> UpdateRangeAsync<T>(IEnumerable<T> entities) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var baseEntities = entities.ToList();
            foreach (var entity in baseEntities)
            {
                var existingEntity = await dbSet.FindAsync(entity.GetType().GetProperty("Id")?.GetValue(entity));
                if (existingEntity != null)
                {
                    entity.CreateDate = existingEntity.CreateDate;
                    entity.ModifyDate = DateTime.UtcNow;
                }
            }
            dbSet.UpdateRange(baseEntities);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteAsync<T>(Guid id) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var entity = await dbSet.FindAsync(id);
            if (entity == null)
            {
                return false;
            }
            dbSet.Remove(entity);
            var success = await _context.SaveChangesAsync() > 0;
            return success;
        }
        public async Task<bool> DeleteRangeAsync<T>(Expression<Func<T, bool>> predicate) where T : BaseEntity
        {
            var dbSet = GetDbSet<T>();
            var entities = await dbSet.Where(predicate).ToListAsync();
            if (entities.Count == 0)
            {
                return false;
            }
            dbSet.RemoveRange(entities);
            return await _context.SaveChangesAsync() > 0;
        }
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }
        public async Task CommitTransactionAsync()
        {
            await _transaction.CommitAsync();
        }
        public async Task RollbackTransactionAsync()
        {
            await _transaction.RollbackAsync();
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
        public void Dispose()
        {
            _transaction?.Dispose();
            _context.Dispose();
        }
        public async Task<List<T>> GetJoinedPagedListAsync<T>(
            int take,
            int skip,
            Expression<Func<T, bool>>? predicate = null,
            string? orderBy = null,
            bool orderByDescending = true,
            bool disableTracking = true,
            Expression<Func<T, object>>? includeNavigationProperty = null
        ) where T : BaseEntity
        {
            IQueryable<T> query = GetDbSet<T>();
            if (disableTracking)
            {
                query = query.AsNoTracking();
            }
            if (predicate != null)
            {
                query = query.Where(predicate);
            }
            if (includeNavigationProperty != null)
            {
                query = query.Include(includeNavigationProperty);
            }
            else
            {
                var navigationProperties = GetNavigationProperties<T>();
                foreach (var navigationProperty in navigationProperties)
                {
                    query = query.Include(navigationProperty);
                }
                // Use split query when loading multiple collections to avoid Cartesian explosion
                if (navigationProperties.Count > 1)
                {
                    query = query.AsSplitQuery();
                }
            }
            if (!string.IsNullOrEmpty(orderBy))
            {
                query = orderByDescending
                    ? query.OrderByDescending(e => EF.Property<object>(e, orderBy))
                    : query.OrderBy(e => EF.Property<object>(e, orderBy));
            }
            else
            {
                query = query.OrderByDescending(x => x.CreateDate);
            }
            query = query.Skip(skip).Take(take);
            return await query.ToListAsync();
        }
    }
}