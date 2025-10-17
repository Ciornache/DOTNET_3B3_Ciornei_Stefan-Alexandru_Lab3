using FluentValidation;
using Microsoft.EntityFrameworkCore;
using BookManagement.Features.Books;
using BookManagement.Persistence;
using BookManagement.Validators;
using BookManagement.Middleware;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<BookManagementContext>(options =>
    options.UseSqlite("Data Source=bookmanagement.db"));
builder.Services.AddScoped<CreateBookHandler>();
builder.Services.AddScoped<GetAllBooksHandler>();
builder.Services.AddScoped<DeleteBookHandler>();
builder.Services.AddScoped<UpdateBookHandler>();
builder.Services.AddScoped<GetBooksPagedHandler>();
builder.Services.AddScoped<GetBooksByAuthorHandler>();
builder.Services.AddScoped<GetBooksSortedHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookValidator>();


var app = builder.Build();

// Add exception handling middleware first in the pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookManagementContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/books", async (CreateBookRequest req, CreateBookHandler handler) =>
    await handler.Handle(req));
app.MapGet("/books", async (int? page, int? pageSize, GetBooksPagedHandler pagedHandler, GetAllBooksHandler allHandler) =>
{
    // If pagination parameters are provided, use paginated handler
    if (page.HasValue || pageSize.HasValue)
    {
        var request = new GetBooksPagedRequest(page ?? 1, pageSize ?? 10);
        return await pagedHandler.Handle(request);
    }
    // Otherwise, return all books
    return await allHandler.Handle(new GetAllBooksRequest());
});
app.MapGet("/books/by-author", async (string author, GetBooksByAuthorHandler handler) =>
{
    var request = new GetBooksByAuthorRequest(author);
    return await handler.Handle(request);
});
app.MapGet("/books/sorted", async (string sortCriteria, GetBooksSortedHandler handler) =>
{
    var request = new GetBooksSortedRequest(sortCriteria);
    return await handler.Handle(request);
});
app.MapDelete("/books/{id:guid}", async (Guid id, DeleteBookHandler handler) =>
    await handler.Handle(new DeleteBookRequest(id)));
app.MapPut("/books/{id:guid}", async (Guid id, UpdateBookRequest req, UpdateBookHandler handler) =>
{
    if (id != req.Id)
    {
        return Results.BadRequest("ID in URL must match ID in request body.");
    }
    return await handler.Handle(req);
});

app.Run();