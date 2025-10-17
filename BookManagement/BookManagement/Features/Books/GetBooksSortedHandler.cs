using Microsoft.EntityFrameworkCore;
using BookManagement.Persistence;
using System.Reflection;
using System.Linq.Expressions;

namespace BookManagement.Features.Books;

public class GetBooksSortedHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(GetBooksSortedRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.SortCriteria))
        {
            throw new ArgumentException("SortCriteria parameter is required.");
        }

        // Parse sort criteria (e.g., "Title:asc,Author:desc")
        var sortItems = request.SortCriteria.Split(',');
        var sortExpressions = new List<(string PropertyName, bool IsAscending, PropertyInfo Property)>();

        foreach (var sortItem in sortItems)
        {
            var parts = sortItem.Trim().Split(':');
            if (parts.Length != 2)
            {
                throw new ArgumentException($"Invalid sort format: '{sortItem}'. Expected format: 'PropertyName:asc' or 'PropertyName:desc'");
            }

            var propertyName = parts[0].Trim();
            var direction = parts[1].Trim().ToLower();

            // Validate direction
            if (direction != "asc" && direction != "desc")
            {
                throw new ArgumentException($"Invalid sort direction: '{direction}'. Use 'asc' or 'desc'");
            }

            // Use reflection to validate property exists on Book entity
            var bookType = typeof(Book);
            var property = bookType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            
            if (property == null)
            {
                var validProperties = bookType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Select(p => p.Name).ToArray();
                throw new ArgumentException($"Invalid property: '{propertyName}'. Valid properties are: {string.Join(", ", validProperties)}");
            }

            sortExpressions.Add((property.Name, direction == "asc", property));
        }

        // Start with the base query
        IQueryable<Book> query = _context.Books;

        // Apply sorting using reflection
        bool isFirst = true;
        foreach (var (propertyName, isAscending, property) in sortExpressions)
        {
            query = ApplySorting(query, propertyName, property.PropertyType, isAscending, isFirst);
            isFirst = false;
        }

        var books = await query.ToListAsync();
        return Results.Ok(books);
    }

    private static IQueryable<Book> ApplySorting(IQueryable<Book> query, string propertyName, Type propertyType, bool isAscending, bool isFirst)
    {
        var parameter = Expression.Parameter(typeof(Book), "b");
        var property = Expression.Property(parameter, propertyName);
        var lambda = Expression.Lambda(property, parameter);

        string methodName;
        if (isFirst)
        {
            methodName = isAscending ? "OrderBy" : "OrderByDescending";
        }
        else
        {
            methodName = isAscending ? "ThenBy" : "ThenByDescending";
        }

        var method = typeof(Queryable).GetMethods()
            .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(typeof(Book), propertyType);

        return (IQueryable<Book>)method.Invoke(null, new object[] { query, lambda })!;
    }
}
