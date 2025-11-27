using System.Security.Claims;
using BlazorApp1;
using BlazorApp1.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = "Client1Cookies"; // Use cookies to save user
        options.DefaultChallengeScheme = "oidc"; // Use OIDC when login is required
    })
    .AddCookie("Client1Cookies", options =>
    {
        options.Cookie.Name = "Client1.Auth";
    })
    .AddOpenIdConnect("oidc", options =>
    {
        options.SignInScheme = "Client1Cookies";
        options.Authority = "https://localhost:5001";
        options.ClientId = "blazor1";
        options.ClientSecret = "49C1A7E1-0C79-4A89-A3D6-A37998FB86B0";
        options.ResponseType = "code";
        options.UsePkce = true;
        options.SaveTokens = true;

        options.GetClaimsFromUserInfoEndpoint = true;
        options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
        options.ClaimActions.MapJsonKey(ClaimTypes.Role, "role");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,
        };

        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("scope2");
        options.Scope.Add("userInfo");
    });

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient();
builder.Services.AddScoped<ApiService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapGet("/authentication/login", async (HttpContext context) =>
{
    await context.ChallengeAsync("oidc", new AuthenticationProperties()
    {
        RedirectUri = "/"
    });
});

app.MapGet("/authentication/logout", (HttpContext context) =>
{
    return Results.SignOut(
        new AuthenticationProperties()
        {
            RedirectUri = "/"
        },
        ["oidc", "Client1Cookies"]
    );
});

app.Run();
