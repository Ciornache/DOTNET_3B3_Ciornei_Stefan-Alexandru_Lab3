using BookManagement.Persistence;
using BookManagement.Validators;
using BookManagement.Features.Books;
using FluentValidation;

namespace BookManagement.Features.Books;

public class CreateBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(CreateBookRequest request)
    {
        var validator = new CreateBookValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }
        
        var book = new Book(Guid.NewGuid(), request.Title, request.Author, request.Year);
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return Results.Created($"/books/{book.Id}", book);
    }
}