using Microsoft.EntityFrameworkCore;
using BookManagement.Persistence;
using BookManagement.Validators;
using FluentValidation;

namespace BookManagement.Features.Books;

public class UpdateBookHandler(BookManagementContext context)
{
    private readonly BookManagementContext _context = context;
    
    public async Task<IResult> Handle(UpdateBookRequest request)
    {
        var validator = new UpdateBookValidator();
        var validationResult = await validator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new ValidationException(errors);
        }

        var existingBook = await _context.Books.FirstOrDefaultAsync(b => b.Id == request.Id);
        if (existingBook == null)
        {
            throw new KeyNotFoundException($"Book with ID {request.Id} not found");
        }

        var updatedBook = new Book(request.Id, request.Title, request.Author, request.Year);
        _context.Books.Remove(existingBook);
        _context.Books.Add(updatedBook);
        await _context.SaveChangesAsync();

        return Results.Ok(updatedBook);
    }
}
