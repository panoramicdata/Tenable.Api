# Testing

## Unit tests

`Tenable.Api.Test` needs no network and runs in CI on every push and pull request:

```shell
dotnet test --project Tenable.Api.Test/Tenable.Api.Test.csproj
```

Every operation has a test that pins its exact HTTP method, path, query string and body, and one that maps a
realistic response (from the examples in Tenable's OpenAPI definitions, extended where they are thin). Skipped
tests fail the run (`failSkips`). `InventoryTests` keeps `docs/endpoints/*.md` and the Refit interfaces in step.

Coverage, as CI collects it:

```shell
dotnet build Tenable.Api.Test/Tenable.Api.Test.csproj
./Tenable.Api.Test/bin/Debug/net11.0/Tenable.Api.Test --coverage --coverage-settings "$PWD/coverage.config" --coverage-output-format cobertura --coverage-output coverage.cobertura.xml
```

(`--coverage-settings` must be an absolute path.)

## Integration tests

`Tenable.Api.IntegrationTest` runs against real Tenable tenants. Tenable's APIs are commercial cloud services with no
Docker image or public sandbox (the `tenable/nessus` and `tenable/was-scanner` images are scanners, not these APIs), so
the tests use credentials you supply, one set per API:

```powershell
# Attack Surface Management
dotnet user-secrets set Tenable:Asm:ApiKey <ASM API key> --project Tenable.Api.IntegrationTest
# cloud.tenable.com: Vulnerability Management, Platform and Settings, Web App Scanning, MSSP, Exposure Management, PCI ASV
dotnet user-secrets set Tenable:Cloud:AccessKey <access key> --project Tenable.Api.IntegrationTest
dotnet user-secrets set Tenable:Cloud:SecretKey <secret key> --project Tenable.Api.IntegrationTest
# Identity Exposure
dotnet user-secrets set Tenable:IdentityExposure:BaseUrl https://<instance>.tenable.ad --project Tenable.Api.IntegrationTest
dotnet user-secrets set Tenable:IdentityExposure:ApiKey <API key> --project Tenable.Api.IntegrationTest
# Enclave
dotnet user-secrets set Tenable:Enclave:BaseUrl <server URL> --project Tenable.Api.IntegrationTest
dotnet user-secrets set Tenable:Enclave:ApiKey <API key> --project Tenable.Api.IntegrationTest
# Downloads
dotnet user-secrets set Tenable:Downloads:BearerToken <token> --project Tenable.Api.IntegrationTest

dotnet test --project Tenable.Api.IntegrationTest/Tenable.Api.IntegrationTest.csproj
```

- Set only the APIs you have; the tests of an API without settings fail with a message naming the missing setting.
  Nothing is skipped. Filter to one API's tests (for example `--filter-namespace "*.Asm"`) to run just those.
- `Tenable:<Api>:BaseUrl` also overrides the default host of ASM, the cloud (for example `https://fedcloud.tenable.com`)
  and Downloads. For a deployment with a self-signed certificate, set `Tenable:<Api>:TrustedServerCertificateThumbprint`
  (its SHA-256 thumbprint). Certificate validation is never turned off.
- The settings can also be environment variables (`Tenable__Asm__ApiKey`, and so on).
- Never print, log or commit the keys.

**Live verification is pending**: no Tenable tenant is available to the maintainers yet, so the integration tests have
been built but not run. Until they have, every operation is unit-verified only, against Tenable's OpenAPI definitions.

### Safety rules

The tenants are customers' real environments, which cannot be reset, so the live tests only read:

- Every fixture client is **read-only** (`IsReadOnly = true`): it refuses every state-changing request before sending
  it.
- No live test writes. Launching or stopping scans, agent, scanner and network changes, user, group and permission
  changes, asset moves and deletions, licence, container and connector changes are all unit-verified only.

CI does not run the integration tests: that would need Tenable credentials in every build.