using FluentValidation;

namespace Application.Movies.Commands;

public class UpdateMovieCommandValidator : AbstractValidator<UpdateMovieCommand>
{
    public UpdateMovieCommandValidator()
    {
        RuleFor(x => x.MovieId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MinimumLength(3).MaximumLength(255);
        RuleFor(x => x.Description).NotEmpty().MinimumLength(3).MaximumLength(500);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(1, 1000);
        RuleFor(x => x.ReleaseDate)
            .NotEmpty()
            .GreaterThanOrEqualTo(new DateTime(1888, 1, 1))
            .WithMessage("Release date cannot be earlier than 1888-01-01.")
            .LessThanOrEqualTo(_ => DateTime.UtcNow.AddYears(5))
            .WithMessage("Release date cannot be more than 5 years in the future.");
        RuleFor(x => x.AgeRating).IsInEnum();
        RuleFor(x => x.GenreIds).NotEmpty();
        RuleForEach(x => x.GenreIds).NotEmpty();
    }
}
