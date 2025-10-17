using Microsoft.EntityFrameworkCore;
using BookManagement.Persistence;

namespace BookManagement.Features.Books;

public class GetBooksByAuthorHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(GetBooksByAuthorRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Author))
        {
            throw new ArgumentException("Author parameter is required and cannot be empty.");
        }

        var books = await _context.Books
            .Where(b => b.Author.Contains(request.Author))
            .OrderBy(b => b.Id)
            .ToListAsync();
        
        return Results.Ok(books);
    }
}
