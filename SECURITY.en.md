# Security Policy

English | [简体中文](SECURITY.md)

## Supported versions

| Version | Supported |
|---|---|
| `main` | ✅ |
| Latest tag | ✅ |
| Older versions | ❌ |

## Reporting a Vulnerability

**Please do not disclose vulnerability details, exploit code, secrets or user data in public Issues.**

Report privately through GitHub Security Advisories:

<https://github.com/FuGuangzhi1/blog/security/advisories/new>

Please include as much of the following as possible:

- Affected component (API / Angular / React / Docker / CI)
- Reproduction steps and prerequisites
- Impact scope (unauthorized access, data leak, RCE, DoS, etc.)
- Affected version / commit SHA
- Suggested fix direction (optional)

## Response Times

- Acknowledge receipt within 72 hours
- Complete initial triage and reproduction within 7 days
- Credit in the Security Advisory after the fix is released (if you wish)

> 2026-12-10 security update: old commits previously contained DingTalk test application credentials, and the related deprecated integration code has been removed. If that application was ever deployed or is still in use, immediately rotate the token / AES Key / corpId in the DingTalk console and clean up environments deployed from old commits.

## Security Scope

For more detailed backend security documentation, see [`Blog.Fu.API-main/SECURITY.en.md`](Blog.Fu.API-main/SECURITY.en.md), including:

- JWT / refresh token rotation, HttpOnly cookies
- PBKDF2 password hashing and legacy hash upgrades
- Global IP rate limiting and per-endpoint limits for login / search / AI
- Per-user ownership checks for Tus uploaded files
- Upload extension + file header validation
- Production default-password blocking, Swagger disabled, security response headers

## Out of Scope

- Attacks requiring physical device access or a compromised server
- 0-day vulnerabilities in dependencies (please also report upstream)
- Social engineering and phishing
- Default test data / secrets in the local development environment (must not be used in production)
