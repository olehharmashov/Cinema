using FluentValidation;

namespace Application.Movies.Commands;

public class UploadMovieImageCommandValidator : AbstractValidator<UploadMovieImageCommand>
{
    public UploadMovieImageCommandValidator()
    {
        RuleFor(x => x.MovieId).NotEmpty();
        RuleFor(x => x.OriginalName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.FileStream).NotNull();
    }
}
