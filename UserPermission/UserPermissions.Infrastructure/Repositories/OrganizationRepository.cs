using Microsoft.EntityFrameworkCore;
using UserPermissions.Application.Common.Interfaces;
using UserPermissions.Domain.Entities;
using UserPermissions.Infrastructure.Persistence;

namespace UserPermissions.Infrastructure.Repositories;

public class OrganizationRepository : IOrganizationRepository
{
    private readonly AppDbContext _dbContext;

    public OrganizationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Organization>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Organizations
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
    
    public async Task<Organization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Organizations
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Organization organization, CancellationToken cancellationToken = default)
    {
        _dbContext.Organizations.Update(organization);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}