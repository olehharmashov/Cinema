using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Movies;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MovieRepository(ApplicationDbContext context) : IMovieRepository, IMovieQueries
{
    public async Task<IReadOnlyList<Movie>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Movies
            .AsNoTracking()
            .Include(x => x.Genres!)
            .ThenInclude(x => x.Genre)
            .ToListAsync(cancellationToken);
    }

    public async Task<Option<Movie>> GetById(MovieId id, CancellationToken cancellationToken)
    {
        var entity = await context.Movies
            .Include(x => x.Genres!)
            .ThenInclude(x => x.Genre)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Movie>.None;
    }

    public async Task<IReadOnlyList<Movie>> Filter(
        string? title,
        int? durationMinutesFrom,
        int? durationMinutesTo,
        DateTime? releaseDateFrom,
        DateTime? releaseDateTo,
        AgeRating? ageRating,
        DateTime? createdAtFrom,
        DateTime? createdAtTo,
        CancellationToken cancellationToken)
    {
        IQueryable<Movie> query = context.Movies
            .AsNoTracking()
            .Include(x => x.Genres!)
            .ThenInclude(x => x.Genre);

        if (!string.IsNullOrWhiteSpace(title))
        {
            query = query.Where(x => EF.Functions.ILike(x.Title, $"%{title}%"));
        }

        if (durationMinutesFrom.HasValue)
        {
            query = query.Where(x => x.DurationMinutes >= durationMinutesFrom.Value);
        }

        if (durationMinutesTo.HasValue)
        {
            query = query.Where(x => x.DurationMinutes <= durationMinutesTo.Value);
        }

        if (releaseDateFrom.HasValue)
        {
            var from = NormalizeToUtc(releaseDateFrom.Value);
            query = query.Where(x => x.ReleaseDate >= from);
        }

        if (releaseDateTo.HasValue)
        {
            var to = NormalizeToUtc(releaseDateTo.Value);
            query = query.Where(x => x.ReleaseDate <= to);
        }

        if (ageRating.HasValue)
        {
            query = query.Where(x => x.AgeRating == ageRating.Value);
        }

        if (createdAtFrom.HasValue)
        {
            var from = NormalizeToUtc(createdAtFrom.Value);
            query = query.Where(x => x.CreatedAt >= from);
        }

        if (createdAtTo.HasValue)
        {
            var to = NormalizeToUtc(createdAtTo.Value);
            query = query.Where(x => x.CreatedAt <= to);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Option<Movie>> GetByTitle(string title, CancellationToken cancellationToken)
    {
        var entity = await context.Movies
            .FirstOrDefaultAsync(x => x.Title == title, cancellationToken);

        return entity ?? Option<Movie>.None;
    }

    public async Task<Movie> Add(Movie movie, CancellationToken cancellationToken)
    {
        await context.Movies.AddAsync(movie, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task<Movie> Update(Movie movie, CancellationToken cancellationToken)
    {
        context.Movies.Update(movie);
        await context.SaveChangesAsync(cancellationToken);
        return movie;
    }

    public async Task Delete(Movie movie, CancellationToken cancellationToken)
    {
        context.Movies.Remove(movie);
        await context.SaveChangesAsync(cancellationToken);
    }

    private static DateTime NormalizeToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
}
