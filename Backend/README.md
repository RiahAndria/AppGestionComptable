# Stage backend API

This ASP.NET Core API uses the PostgreSQL tables defined in
`../BDD/Script-FINAL-corrige.sql`. Apply that schema and then
`Migrations/001_api_sessions.sql` before starting the API.

## Configuration and startup

Set `APP_GESTION_FINANCE_CONNECTION_STRING` to the PostgreSQL connection
string. Start the API with `dotnet run --project Backend/Stage.Backend.csproj
--urls http://localhost:5080`. The OpenAPI document is available at
`/openapi/v1.json` in development.

The Avalonia desktop app reads its API base address from
`APP_GESTION_FINANCE_API_URL`, defaulting to `http://localhost:5080/` for local
development. Remote API addresses must use HTTPS.

On the first deployment, set `BootstrapAdmin__Login` and
`BootstrapAdmin__Password` (at least 12 characters) to create the initial
administrator. The bootstrap process creates the `ADMIN` role and assigns it
only when no user currently has that role. Remove the bootstrap credentials
after initialization. Do not commit credentials.

Expose the API only over HTTPS in production (directly or through a trusted
TLS-terminating reverse proxy), and keep the PostgreSQL connection private.

## Account and session behavior

Public registration creates an inactive account. An administrator activates
it before it can sign in. Five consecutive incorrect passwords lock an active
account; an administrator must call the unlock endpoint to clear that lock.
Deactivation prevents sign-in and invalidates existing sessions on their next
request. Successful sign-in resets the failed-attempt count.

Authenticated users can read their own account details from `GET /api/users/me`.
The administrator-only user routes provide account listing, activation,
unlocking, and role assignment.

Login returns an opaque bearer token, stored in the database only as a SHA-256
hash. Tokens expire after eight hours; logout revokes the current token.
Administrative routes require an active session and the `ADMIN` role. The API
limits sign-in and registration requests by client IP.

The endpoint examples are in `Backend.http`.
