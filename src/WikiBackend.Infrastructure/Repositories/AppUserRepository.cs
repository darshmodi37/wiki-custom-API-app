using Microsoft.EntityFrameworkCore;
using WikiBackend.Application.Abstractions;
using WikiBackend.Domain.Entities;
using WikiBackend.Infrastructure.Data;

namespace WikiBackend.Infrastructure.Repositories;

public sealed class AppUserRepository(WikiDbContext dbContext) : IAppUserRepository
{
    public Task<AppUser?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.AppUsers.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<IReadOnlyList<AppUser>> SearchAsync(
        string query, CancellationToken cancellationToken = default) =>
        await dbContext.AppUsers
            .Where(u => u.Name.Contains(query) || u.Email.Contains(query))
            .OrderBy(u => u.Name)
            .Take(20)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken = default) =>
        await dbContext.AppUsers.AddAsync(user, cancellationToken);
}
