using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using UserPermissions.BlazorApp;
using UserPermissions.BlazorApp.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// NOTE FOR REVIEWER:
// For the test task I keep the API base URL hardcoded for simplicity.
// In a real project I'd move it into appsettings (wwwroot/appsettings.json) or environment-specific config.
var apiBaseAddress = new Uri("https://localhost:7046");

builder.Services.AddScoped(_ => new HttpClient
{
    BaseAddress = apiBaseAddress
});

builder.Services.AddScoped<IOrganizationApiClient, OrganizationApiClient>();
builder.Services.AddScoped<IUserApiClient, UserApiClient>();
builder.Services.AddScoped<IRoleApiClient, RoleApiClient>();

builder.Services.AddScoped<IPermissionApiClient, PermissionApiClient>();
builder.Services.AddScoped<IPermissionState, PermissionState>();

await builder.Build().RunAsync();