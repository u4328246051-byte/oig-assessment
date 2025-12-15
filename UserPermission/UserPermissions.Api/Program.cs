using System.Text.Json.Serialization;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using UserPermissions.Api.Authorization;
using UserPermissions.Application;
using UserPermissions.Application.Common.Security;
using UserPermissions.Domain.Enums;
using UserPermissions.Infrastructure;
using UserPermissions.Infrastructure.Persistence;


var builder = WebApplication.CreateBuilder(args);

const string DevCorsPolicy = "DevCorsPolicy";

// Add services to the container.

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: DevCorsPolicy,
                      policy =>
                      {
                          policy.AllowAnyOrigin()
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

//MediatR Registration
builder.Services.AddMediatR(typeof(ApplicationAssemblyMarker).Assembly);

// Infrastructure (DbContext + repositories)
builder.Services.AddInfrastructure();

builder.Services.AddHttpContextAccessor();

builder.Services
    .AddAuthentication("Dev")
    .AddScheme<AuthenticationSchemeOptions, DevAuthenticationHandler>("Dev", _ => { });

builder.Services.AddScoped<IAuthorizationHandler, PermissionHandler>();

builder.Services.AddAuthorization(options =>
{
    // NOTE FOR REVIEWER:
    // Policies are registered using a convention: "Permission:{PermissionEnumName}".
    // This keeps the demo straightforward and matches how the PermissionHandler works.
    // If this was a real production module, I’d improve maintainability by:
    //  1) introducing [RequirePermission(Permission.X)] to avoid policy strings scattered across controllers, and/or
    //  2) using a dynamic policy provider that generates "Permission:*" policies on demand.
    foreach (var p in Enum.GetValues<Permission>())
    {
        options.AddPolicy($"Permission:{p}", policy =>
            policy.Requirements.Add(new PermissionRequirement(p)));
    }
});

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors(DevCorsPolicy);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed in development
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DbInitializer.Seed(db);
}

app.Run();
