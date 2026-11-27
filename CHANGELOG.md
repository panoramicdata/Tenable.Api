# Changelog

## Unreleased

## 1.0

Initial release.

- Typed Refit clients on System.Text.Json for every non-deprecated operation (669) in Tenable's published OpenAPI
  definitions:
  - `TenableAsmClient`: Attack Surface Management (79).
  - `TenableCloudClient`: Vulnerability Management (143), Platform and Settings (166), Web App Scanning (46), MSSP (33),
    Exposure Management (24) and PCI ASV (6).
  - `TenableIdentityExposureClient`: Identity Exposure (131).
  - `TenableEnclaveClient`: Enclave Container Security and platform (38).
  - `TenableDownloadsClient`: Downloads (3).
- Read-only mode on every client: refuses writes and acting GETs before they are sent, and allows the documented
  read-only POSTs (searches, counts, export requests).
- Retries with back-off for 429, 503, idempotent 5xx and failed connections, honouring `Retry-After`; per-attempt
  timeouts; certificate pinning by SHA-256 thumbprint.
- Credentials never leave in a redirect, a URL, a log or an exception message; keys with control characters are refused.
- Tolerant models for Tenable's loose JSON (numbers and booleans as strings, unknown enum values, null lists).
- Unit-verified against Tenable's definitions (1,334 tests, 100% line and branch coverage). Read-only live tests are
  included but have not yet been run against a tenant.
