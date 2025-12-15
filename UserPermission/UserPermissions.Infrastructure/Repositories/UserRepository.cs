using Microsoft.EntityFrameworkCore;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Domain.Entities;
using UserPermissions.Infrastructure.Persistence;

namespace UserPermissions.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<User>> GetByOrganizationIdsAsync(
        IReadOnlyCollection<Guid> organizationIds,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .Where(u => organizationIds.Contains(u.OrganizationId))
            .ToListAsync(cancellationToken);
    }
    
    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // no AsNoTracking here because we may modify and update
        return await _dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
    
    public async Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        _dbContext.Users.Update(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}