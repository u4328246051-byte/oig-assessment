# User Permissions Management Module (Users / Roles / Organizations)

A small module that demonstrates:
- **REST API + CQRS + DDD-style domain**
- **Organization hierarchy** (unlimited depth)
- **Role-based permissions** (static permission list defined in code)
- **Blazor UI** (simple pages for browsing + editing)
- **Access control** applied to **all API endpoints** and **UI pages**

---

## Features (what’s implemented)

### Organizations
- Tree view of the org hierarchy (unlimited depth)
- Navigate between org levels (tree component)
- Edit organization:
  - Rename
  - Change parent (move in hierarchy)
  - Cycle prevention (can’t move under itself or descendants)

### Users
- List users for a selected org **including all descendants**
- Search users by partial name match
- Edit user:
  - Update name/email
  - Assign roles **only from user’s org and its ancestors** (hierarchical rule)

### Roles
- List roles by selected org
- Edit role:
  - Rename role
  - Edit permissions for the role

### Permissions & Access Control
- Permission list is defined as an enum in code (static set)
- Permissions are granted via assigned roles
- API endpoints are protected using ASP.NET **policies**
- UI pages/components hide content when a user lacks the needed permission

---

## Project structure

Typical Clean Architecture slice:

- `UserPermissions.Domain`
  - Entities: `Organization`, `User`, `Role`
  - Enum: `Permission`
- `UserPermissions.Application`
  - CQRS handlers (MediatR)
  - Repository interfaces
  - Permission calculation service contract
- `UserPermissions.Infrastructure`
  - EF Core DbContext
  - Repositories
  - DbInitializer (dev seed data)
- `UserPermissions.Api`
  - REST controllers
  - Authentication/Authorization configuration
  - Dev auth handler (local testing)
- `UserPermissions.BlazorApp`
  - Pages: `/organizations`, `/users`, `/roles`, edit pages by id
  - Organization tree component
  - PermissionState service for UI gating

---

## Business rules (important)

### Organization hierarchy
- An organization can have unlimited child depth.
- Re-parenting is validated to prevent cycles:
  - Parent can’t be self
  - Parent can’t be a descendant

### Role assignment rule
A user can be assigned roles **only** from:
- their own organization
- any **ancestor** organization above them

Roles from descendants or siblings are not allowed for assignment.

### Users list scope
For a selected organization, the users list includes:
- users in that organization
- users in **all descendant** organizations

### “Minimal data returned”
List endpoints return DTOs (list-item models), not full entities.

---

## Authentication (why it exists + how it works)

This repo includes a **Dev authentication mode** so you can test permissions locally without setting up a full identity provider.

### DevAuthenticationHandler
- Implements a custom auth scheme `"Dev"`
- Identifies the current user by:
  1) `X-User-Id` request header (optional)
  2) otherwise uses the first seeded user from DB
- Creates a `ClaimsPrincipal` with:
  - `ClaimTypes.NameIdentifier` = userId
  - `"org_id"` = organizationId

### Why `org_id` is needed?
Some rules and UI rely on knowing the current user’s organization for scoping and navigation.
In production you typically get this from:
- JWT claims
- database lookup
- or identity provider profile

### Production recommendation
Replace Dev auth with:
- JWT Bearer (Auth0/Azure AD/etc.)
- Cookie auth (ASP.NET Identity)
- OIDC

Keep the same permission policy approach.

---

## How authorization is applied

### API
Each endpoint uses policies like:
- `[Authorize(Policy = "Permission:ViewUserList")]`

Policies are registered for every `Permission` enum member.

### UI (Blazor)
UI calls:
- `GET /api/me/permissions`

Then uses a small component:
- `<RequirePermission Permission="Permission.EditRole"> ... </RequirePermission>`

This hides edit links/buttons when the user doesn’t have access.

---

## Diagrams

### Architecture
![Architecture](2.jpg)

### Data model
![Data model](1.jpg)

---

## Note about requirements ambiguity (roles: parents vs descendants)

The original task description contains two statements that point in opposite directions:

- It says a user receives permissions based on roles in their organization and its **descendants**.
- It also says roles available to the user may come from their organization or any **parent** organization above it.

These rules conflict (downward vs upward inheritance).  
In this implementation, I chose the **ancestor-based** rule for role availability/assignment:

- Users can be assigned roles only from their org and its **ancestors**.

Reason: this matches common real-world org models (parents define standards, children inherit), and avoids security issues where parent users would inherit roles defined in child orgs.

At the same time, **user listing** follows the explicit requirement:
- Users are listed for the selected organization and all its **descendants**.

---

## How I’d integrate this module into an existing microservices system

I’d ship this as a separate **Permissions/Identity microservice** (bounded context).  
Reason: org hierarchy + roles + permission evaluation must be **one source of truth**, otherwise every service will re-implement rules and drift over time.

### Integration pattern
- Put it behind an **API Gateway/BFF** (optional but common).
- Each service still does:
  - **AuthN**: validate JWT (who the user is)
  - **AuthZ**: check required permission for sensitive endpoints

### How other services check permissions
I’d use one of these approaches:
1) **JWT contains permissions** (fastest) with short TTL → services just validate token + policy
2) **Call Permissions service** to check permissions (authoritative) + cache results (Redis)
3) Hybrid: JWT for common checks, service call for rare/high-risk checks

### Tools I’d use
- JWT/OIDC (Auth0/Azure AD/Keycloak) instead of Dev auth
- ASP.NET Core **policy-based authorization**
- DB: SQL (best for hierarchy + relations)
- Redis (optional) for caching effective permissions

### Compatibility with existing business rules
- Keep all rules (org hierarchy, allowed roles, permission calculation) in **one module/service**.
- Expose a small stable contract like:
  - `GET /api/me/permissions`
  - (optional) `POST /api/permissions/check`
- Avoid duplicating logic in other microservices; they only enforce policies using permissions from JWT or the permissions service.

---

## Future improvements (scaling / reliability)

If orgs/users/roles grow significantly:

- **Hierarchy queries**: use a Closure Table (`AncestorId`, `DescendantId`, `Depth`) or materialized path for fast subtree queries.
- **Permissions caching**: cache effective permissions per user (memory/Redis) and invalidate on user-role/role-permission changes.
- **API performance**: add pagination to user list endpoints and ensure projections (`Select DTO`) instead of loading full entities.
- **Indexes**:
  - `Users(OrganizationId)`, unique `Users(Email)`, optional `Users(Name)` index for search
  - `Roles(OrganizationId)`
  - `UserRoles(UserId, RoleId)`
  - `RolePermissions(RoleId)`
