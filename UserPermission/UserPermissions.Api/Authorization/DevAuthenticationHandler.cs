using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using UserPermissions.Infrastructure.Persistence;

namespace UserPermissions.Api.Authorization;

public class DevAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly AppDbContext _db;

    public DevAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        AppDbContext db)
        : base(options, logger, encoder, clock)
    {
        _db = db;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // Optional: allow overriding via header
        var header = Request.Headers["X-User-Id"].FirstOrDefault();

        Guid userId;
        if (!Guid.TryParse(header, out userId))
        {
            var firstUser = await _db.Users.AsNoTracking().FirstOrDefaultAsync();
            if (firstUser is null)
                return AuthenticateResult.NoResult();

            userId = firstUser.Id;
        }

        // Load org id for claim (minimal select)
        var orgId = await _db.Users
            .AsNoTracking()
            .Where(u => u.Id == userId)
            .Select(u => (Guid?)u.OrganizationId)
            .FirstOrDefaultAsync();

        // If user somehow not found (shouldn't happen), no auth
        if (orgId is null)
            return AuthenticateResult.NoResult();

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim("org_id", orgId.Value.ToString())
        };

        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return AuthenticateResult.Success(ticket);
    }
}
