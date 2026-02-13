using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Logging;

var builder = WebApplication.CreateBuilder(args);

var oidcSection = builder.Configuration.GetSection("Oidc");
var authority = oidcSection["Authority"]?.Trim();
var clientId = oidcSection["ClientId"]?.Trim();
var clientSecret = oidcSection["ClientSecret"];

if (string.IsNullOrWhiteSpace(authority) || string.IsNullOrWhiteSpace(clientId))
{
    throw new InvalidOperationException(
        "Configure the OIDC authority and client id in the Oidc section of the configuration before starting the app."
    );
}

IdentityModelEventSource.ShowPII = true;

// Add services to the container.
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(
        OpenIdConnectDefaults.AuthenticationScheme,
        options =>
        {
            options.Authority = authority;
            options.ClientId = clientId;
            if (!string.IsNullOrWhiteSpace(clientSecret))
            {
                options.ClientSecret = clientSecret;
            }
            options.ResponseType = "code";
            options.UsePkce = true;
            options.Scope.Clear();
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.Scope.Add("email");
            options.GetClaimsFromUserInfoEndpoint = true;
            options.SaveTokens = true;
            options.TokenValidationParameters.NameClaimType = "name";
            options.TokenValidationParameters.RoleClaimType = "role";
        }
    );

builder.Services.AddAuthorization();
builder.Services.AddHttpClient(
    "oidc",
    client =>
    {
        if (Uri.TryCreate(authority, UriKind.Absolute, out var authorityUri))
        {
            client.BaseAddress = new Uri(authorityUri.GetLeftPart(UriPartial.Authority));
        }
    }
);

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
