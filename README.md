# SafeVault

Educational single-project ASP.NET Core 9 Web API demonstrating staged implementation of secure coding, authentication, and authorization patterns.

## Current Feature Set

### Input Validation & Sanitization

- `InputSanitizer` strips HTML tags, dangerous characters, enforces allow‑list username pattern, caps length.
- Front-end form (`wwwroot/webform.html`) uses CSP, pattern, required + length attributes.

### Secure Data Access

- Repository pattern with parameterized ADO.NET queries (`UserRepository`) preventing SQL injection.
- Connection factory abstraction (`DbConnectionFactory`).

### Authentication & Authorization

- BCrypt password hashing (`BcryptPasswordHasher`).
- JWT issuance (`JwtTokenService`) with HMAC SHA256 and short (1h) lifetime.
- ASP.NET Identity (in-memory) for user + role management (`IdentityContext`, `ApplicationUser`).
- Role-based protection: `AdminOnly` and `UserOrAdmin` policies; `[Authorize(Roles="admin")]` & `[Authorize(Policy="UserOrAdmin")]` endpoints.
- Refresh token demo (in-memory) via `InMemoryRefreshTokenStore`.

### Security Hardening Basics

- Security headers (X-Content-Type-Options, X-Frame-Options, CSP in form).
- HTTPS redirection + HSTS (dev demo; configure properly in prod).
- Input validation tests & XSS mitigation tests.

### Tests (NUnit)

- `TestInputValidation` (valid/invalid usernames, email normalization).
- `TestSqlInjection` (ensures parameter usage + rejects injection payloads).
- `TestXss` (sanitization removes tags & truncates long input).
- `TestAuth` (password hashing verify; JWT contains role claim).

## Run Locally

```powershell
cd "d:\Dev\.Net Learning\VS CODE\SafeVault"
dotnet restore
dotnet build
dotnet run
```
Browse OpenAPI (if enabled in Development): `/openapi/v1.json` or Swagger UI if later added.

Form page: <https://localhost:7000/webform.html> (or <http://localhost:5000> if HTTPS disabled).

## User Secrets / Configuration

```powershell
cd "d:\Dev\.Net Learning\VS CODE\SafeVault"
dotnet user-secrets set "ConnectionStrings:Default" "Server=.;Database=SafeVault;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet user-secrets set "Jwt:Key" "CHANGE_ME_TO_32+_BYTES_SECRET" 
```

## Example Auth Flow (HTTP)

1. Register

```http
POST /api/auth/register
Content-Type: application/json

{ "username": "alice", "password": "P@ssw0rd!", "role": "admin" }
```

1. Login

```http
POST /api/auth/login
Content-Type: application/json

{ "username": "alice", "password": "P@ssw0rd!" }
```

Response includes `token` and `refreshToken`.

1. Call admin endpoint

```http
GET /api/auth/admin/panel
Authorization: Bearer <token>
```

## Run Tests

```powershell
dotnet test
```
Filter:

```powershell
dotnet test --filter TestAuth
```

## Notes

This code is for learning: not production hardened. For production, externalize secrets, enforce HTTPS only, rotate keys, use persistent stores, add monitoring & auditing.

---
Maintained for Secure Coding & Auth learning modules.
