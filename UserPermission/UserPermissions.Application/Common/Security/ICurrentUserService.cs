namespace UserPermissions.Application.Common.Security;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    Guid? OrganizationId { get; }
}