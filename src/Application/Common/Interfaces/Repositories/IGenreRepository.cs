using Domain.Genres;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface IGenreRepository
{
    Task<Option<Genre>> GetById(GenreId id, CancellationToken cancellationToken);
    Task<Option<Genre>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Genre>> GetByIds(IReadOnlyList<GenreId> ids, CancellationToken cancellationToken);
    Task<Genre> Add(Genre genre, CancellationToken cancellationToken);
}
