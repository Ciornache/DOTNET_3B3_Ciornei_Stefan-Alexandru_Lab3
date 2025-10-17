using Microsoft.EntityFrameworkCore;
using BookManagement.Persistence;

namespace BookManagement.Features.Books;

public class GetBooksPagedHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(GetBooksPagedRequest request)
    {
        if (request.Page < 1)
        {
            throw new ArgumentException("Page must be greater than 0.");
        }
        
        if (request.PageSize < 1 || request.PageSize > 100)
        {
            throw new ArgumentException("PageSize must be between 1 and 100.");
        }
        
        var skip = (request.Page - 1) * request.PageSize;
        
        var books = await _context.Books
            .OrderBy(b => b.Id)
            .Skip(skip)
            .Take(request.PageSize)
            .ToListAsync();
        
        return Results.Ok(books);
    }
}
