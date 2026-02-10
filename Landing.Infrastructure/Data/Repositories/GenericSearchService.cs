using System.Linq.Expressions;
using System.Reflection;
using Landing.Domain.Entities.Base;
using Landing.Domain.Interfaces.Services;
using Landing.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Landing.Infrastructure.Data.Repositories
{
    public class GenericSearchService : IGenericSearchService
    {
        private readonly LandingContext _context;

        public GenericSearchService(LandingContext context)
        {
            _context = context;
        }

        public async Task<List<T>> SearchAsync<T>(
            Dictionary<string, string> propertySearchTerms,
            string? navigationPropertyPath,
            bool disableTracking = true,
            int skip = 0,
            int take = 10,
            string? orderByProperty = null,
            bool orderByDescending = true,
            DateTime? startDate = null,
            DateTime? endDate = null
        ) where T : BaseEntity
        {
            IQueryable<T> query = BuildQuery<T>(
                propertySearchTerms,
                navigationPropertyPath,
                disableTracking,
                startDate,
                endDate);

            query = ApplyOrdering(query, orderByProperty, orderByDescending);

            var data = await query.Skip(skip).Take(take).ToListAsync();
            return data;
        }

        public async Task<int> CountAsync<T>(
            Dictionary<string, string> propertySearchTerms,
            string? navigationPropertyPath,
            bool disableTracking = true,
            DateTime? startDate = null,
            DateTime? endDate = null
        ) where T : BaseEntity
        {
            IQueryable<T> query = BuildQuery<T>(
                propertySearchTerms,
                search: null,
                disableTracking: true,
                startDate,
                endDate);

            return await query.CountAsync();
        }

        private IQueryable<T> BuildQuery<T>(
            Dictionary<string, string> propertySearchTerms,
            string? search,
            bool disableTracking,
            DateTime? startDate,
            DateTime? endDate
        ) where T : BaseEntity
        {
            IQueryable<T> query = _context.Set<T>();

            if (disableTracking)
                query = query.AsNoTracking();

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression? combinedPredicate = BuildPredicate(parameter, propertySearchTerms, startDate, endDate);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var searchExpression = BuildTextSearchPredicate<T>(parameter, search);
                combinedPredicate = combinedPredicate == null
                    ? searchExpression
                    : Expression.AndAlso(combinedPredicate, searchExpression);
            }

            if (combinedPredicate != null)
            {
                var lambdaFilter = Expression.Lambda<Func<T, bool>>(combinedPredicate, parameter);
                query = query.Where(lambdaFilter);
            }

            return query;
        }
        
        private static Expression BuildTextSearchPredicate<T>(ParameterExpression parameter, string search)
        {
            Expression? orExpressions = null;
            var stringProps = typeof(T).GetProperties()
                .Where(p => p.PropertyType == typeof(string) && p.CanRead);

            foreach (var prop in stringProps)
            {
                var propertyExp = Expression.Property(parameter, prop);
                var method = typeof(DbFunctionsExtensions).GetMethod(
                    nameof(DbFunctionsExtensions.Like),
                    new[] { typeof(DbFunctions), typeof(string), typeof(string) }
                ) ?? throw new InvalidOperationException("EF.Functions.Like not found.");

                var likeCall = Expression.Call(
                    method,
                    Expression.Constant(EF.Functions),
                    propertyExp,
                    Expression.Constant($"%{search}%")
                );

                orExpressions = orExpressions == null
                    ? likeCall
                    : Expression.OrElse(orExpressions, likeCall);
            }

            return orExpressions ?? Expression.Constant(false);
        }

        private Expression? BuildPredicate(
            ParameterExpression parameter,
            Dictionary<string, string> propertySearchTerms,
            DateTime? startDate,
            DateTime? endDate)
        {
            Expression? finalPredicate = null;

            if (startDate.HasValue || endDate.HasValue)
            {
                var createDateProperty = Expression.Property(parameter, nameof(BaseEntity.CreateDate));
                if (startDate.HasValue)
                {
                    var startPredicate =
                        Expression.GreaterThanOrEqual(createDateProperty, Expression.Constant(startDate.Value));
                    finalPredicate = startPredicate;
                }

                if (endDate.HasValue)
                {
                    var endPredicate = Expression.LessThan(createDateProperty,
                        Expression.Constant(endDate.Value.Date.AddDays(1)));
                    finalPredicate = finalPredicate == null
                        ? endPredicate
                        : Expression.AndAlso(finalPredicate, endPredicate);
                }
            }

            foreach (var (propertyName, searchTerm) in propertySearchTerms)
            {
                if (string.IsNullOrEmpty(searchTerm)) continue;

                try
                {
                    MemberExpression propertyExpression = GetNestedPropertyExpression(parameter, propertyName);
                    Expression? filterExpression = BuildFilterForProperty(propertyExpression, searchTerm);

                    if (filterExpression != null)
                    {
                        finalPredicate = finalPredicate == null
                            ? filterExpression
                            : Expression.AndAlso(finalPredicate, filterExpression);
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(
                        $"[Warning] Search filter ignored. Could not find property '{propertyName}'. Details: {ex.Message}");
                }
            }

            return finalPredicate;
        }

        private IQueryable<T> ApplyOrdering<T>(IQueryable<T> query, string? orderByProperty, bool orderByDescending)
            where T : BaseEntity
        {
            if (!string.IsNullOrEmpty(orderByProperty))
            {
                try
                {
                    var parameter = Expression.Parameter(typeof(T), "x");
                    var property = GetNestedPropertyExpression(parameter, orderByProperty);
                    var lambda = Expression.Lambda(property, parameter);

                    var orderByMethodName = orderByDescending ? "OrderByDescending" : "OrderBy";
                    var orderByCall = Expression.Call(
                        typeof(Queryable),
                        orderByMethodName,
                        new Type[] { typeof(T), property.Type },
                        query.Expression,
                        Expression.Quote(lambda)
                    );

                    return query.Provider.CreateQuery<T>(orderByCall);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(
                        $"[Warning] Invalid 'orderByProperty': '{orderByProperty}'. Defaulting to CreateDate ordering. Details: {ex.Message}");
                }
            }

            return orderByDescending
                ? query.OrderByDescending(x => x.CreateDate)
                : query.OrderBy(x => x.CreateDate);
        }

        private MemberExpression GetNestedPropertyExpression(Expression expression, string propertyName)
        {
            return propertyName.Split('.').Aggregate(expression, Expression.Property) as MemberExpression
                   ?? throw new ArgumentException(
                       $"Property '{propertyName}' is not a valid member of type '{expression.Type.Name}'.");
        }

        private Expression? BuildFilterForProperty(MemberExpression property, string searchTerm)
        {
            var propertyType = property.Type;
            var effectiveType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            if (effectiveType == typeof(string))
            {
                var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                var propertyLower = Expression.Call(property, toLowerMethod!);
                var searchTermLower = Expression.Constant(searchTerm.ToLower());

                return Expression.Call(propertyLower, containsMethod!, searchTermLower);
            }

            if (effectiveType == typeof(Guid) && Guid.TryParse(searchTerm, out var guidValue))
            {
                return Expression.Equal(property, Expression.Constant(guidValue, propertyType));
            }

            if (effectiveType.IsEnum && Enum.TryParse(effectiveType, searchTerm, true, out var enumValue))
            {
                return Expression.Equal(property, Expression.Constant(enumValue, propertyType));
            }

            try
            {
                var parsedValue = Convert.ChangeType(searchTerm, effectiveType);
                return Expression.Equal(property, Expression.Constant(parsedValue, propertyType));
            }
            catch (Exception)
            {
                Console.WriteLine(
                    $"[Info] Could not convert search term '{searchTerm}' to type '{effectiveType.Name}'.");
                return null;
            }
        }

        public Dictionary<string, string> CreateDictionaryFromDto<T>(T dto) where T : class
        {
            var dictionary = new Dictionary<string, string>();
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (var property in properties)
            {
                var value = property.GetValue(dto);
                if (value != null && !string.IsNullOrWhiteSpace(value.ToString()))
                {
                    string stringValue = value switch
                    {
                        DateTime dateTimeValue => dateTimeValue.ToString("o"),
                        _ => value.ToString() ?? string.Empty,
                    };
                    dictionary.Add(property.Name, stringValue);
                }
            }

            return dictionary;
        }
    }
}