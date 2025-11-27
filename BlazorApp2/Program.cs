using System.Security.Claims;
using BlazorApp2.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = "Client2Cookies"; // Use cookies to save user
        options.DefaultChallengeScheme = "oidc"; // Use OIDC when login is required
    })
    .AddCookie("Client2Cookies", options =>
    {
        options.Cookie.Name = "Client2.Auth";
    })
    .AddOpenIdConnect("oidc", options =>
    {
        options.SignInScheme = "Client2Cookies";
        options.Authority = "https://localhost:5001";
        options.ClientId = "blazor2";
        options.ClientSecret = "49C1A7E1-0C79-4A89-A3D6-A37998FB86B0";
        options.ResponseType = "code";
        options.UsePkce = true;
        options.SaveTokens = true;

        options.GetClaimsFromUserInfoEndpoint = true;
        options.ClaimActions.MapJsonKey(ClaimTypes.Name, "name");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = ClaimTypes.Name,
        };

        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("scope2");
    });

builder.Services.AddCascadingAuthenticationState();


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
        ["oidc", "Client2Cookies"]
    );
});

app.Run();
