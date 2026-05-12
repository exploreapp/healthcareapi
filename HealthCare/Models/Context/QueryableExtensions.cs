using System;
using System.Linq.Expressions;

namespace HealthCare.Models.Context
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyOrder<T>(this IQueryable<T> source, string orderBy)
        {
            if (string.IsNullOrWhiteSpace(orderBy))
                return source;

            var parts = orderBy.Trim().Split(' ', 2);
            string propertyName = parts[0];
            bool descending = parts.Length > 1 &&
                             parts[1].ToLowerInvariant() is "desc" or "descending";

            var parameter = Expression.Parameter(typeof(T), "x");
            var property = Expression.PropertyOrField(parameter, propertyName);
            var lambda = Expression.Lambda(property, parameter);

            string methodName = descending ? "OrderByDescending" : "OrderBy";
            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(T), property.Type);

            return (IQueryable<T>)method.Invoke(null, new object[] { source, lambda })!;
        }
    }
}

