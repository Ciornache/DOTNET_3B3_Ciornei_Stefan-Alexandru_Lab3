using FluentValidation;
using BookManagement.Features.Books;

namespace BookManagement.Validators;

public class CreateBookValidator : AbstractValidator<CreateBookRequest>
{
    public CreateBookValidator()
    {
        RuleFor(x => x.Title).NotNull().NotEmpty().MinimumLength(1).WithMessage("Title is required and cannot be empty.");
        RuleFor(x => x.Author).NotNull().NotEmpty().MinimumLength(2).WithMessage("Author must be at least 2 characters long.");
        RuleFor(x => x.Year).GreaterThan(0).LessThanOrEqualTo(DateTime.Now.Year).WithMessage("Year must be a valid year.");
    }
}