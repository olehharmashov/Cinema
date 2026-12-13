using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Domain.Genres;
using LanguageExt;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class GenreRepository(ApplicationDbContext context) : IGenreRepository, IGenreQueries
{
    public async Task<IReadOnlyList<Genre>> GetAll(CancellationToken cancellationToken)
    {
        return await context.Genres.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Option<Genre>> GetById(GenreId id, CancellationToken cancellationToken)
    {
        var entity = await context.Genres
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity ?? Option<Genre>.None;
    }

    public async Task<Option<Genre>> GetByName(string name, CancellationToken cancellationToken)
    {
        var entity = await context.Genres
            .FirstOrDefaultAsync(x => x.Name == name, cancellationToken);

        return entity ?? Option<Genre>.None;
    }

    public async Task<IReadOnlyList<Genre>> GetByIds(IReadOnlyList<GenreId> ids, CancellationToken cancellationToken)
    {
        return await context.Genres
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<Genre> Add(Genre genre, CancellationToken cancellationToken)
    {
        await context.Genres.AddAsync(genre, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return genre;
    }
}
