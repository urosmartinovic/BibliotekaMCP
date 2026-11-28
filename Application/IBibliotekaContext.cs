using Domain;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IBibliotekaContext
    {
        DbSet<Knjiga> Knjige { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
