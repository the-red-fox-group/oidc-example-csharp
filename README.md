# OIDC Client Sample (ASP.NET Core)

This repo is a minimal OpenID Connect (OIDC) client that uses the Authorization Code flow with PKCE to authenticate users and call the UserInfo endpoint.

## Key behaviors

- Uses cookie auth as the local session and OIDC as the challenge scheme.
- Authorization Code flow with PKCE (`ResponseType = code`, `UsePkce = true`).
- Requests `openid`, `profile`, and `email` scopes.
- Retrieves claims from the UserInfo endpoint and stores tokens in the auth session.
- Exposes a protected endpoint at `/UserInfo/me` that calls the UserInfo endpoint with the access token.
- Adds OpenAPI in development for quick inspection.

## Configuration

Set values in `appsettings.json` (or `appsettings.Development.json`):

- `Oidc:Authority` - Issuer URL for your identity provider.
- `Oidc:ClientId` - OIDC client id.
- `Oidc:ClientSecret` - Client secret (optional for public clients).
- `Oidc:UserInfoEndpoint` - Optional override for the UserInfo endpoint; defaults to `${Authority}/connect/userinfo` if empty.

## Run

1. Update the `Oidc` settings.
2. Start the app and browse to `/UserInfo/me` to trigger the OIDC login flow.

## OIDC Standards

- OpenID Connect Core 1.0: https://openid.net/specs/openid-connect-core-1_0.html
- OpenID Connect Discovery 1.0: https://openid.net/specs/openid-connect-discovery-1_0.html
