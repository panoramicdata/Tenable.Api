# Implementing endpoints

This is the contract for adding Tenable REST operations to Tenable.Api. The ASM `tags`, `global` and `alerts`
categories are the worked example: `Asm/Interfaces/IAsmTags.cs`, `IAsmGlobal.cs`, `IAsmAlerts.cs`, the models in
`Asm/Models/`, `TenableAsmClient.Tags.cs`, `Tenable.Api.Test/Asm/AsmTagsTests.cs` (and the other two), and
`Tenable.Api.IntegrationTest/Asm/AsmReadTests.cs`. Copy their shape.

## Clients and products

| Product | Client, and where its groups live | docs/endpoints prefix | Interface prefix | Folder and namespace |
|---|---|---|---|---|
| Attack Surface Management | `TenableAsmClient.<Group>` | `asm-` | `IAsm` | `Asm` |
| Vulnerability Management | `TenableCloudClient.VulnerabilityManagement.<Group>` | `vm-` | `IVm` | `VulnerabilityManagement` |
| Platform and Settings | `TenableCloudClient.Platform.<Group>` | `platform-` | `IPlatform` | `Platform` |
| Web App Scanning | `TenableCloudClient.WebAppScanning.<Group>` | `was-` | `IWas` | `WebAppScanning` |
| MSSP | `TenableCloudClient.Mssp.<Group>` | `mssp-` | `IMssp` | `Mssp` |
| Exposure Management | `TenableCloudClient.ExposureManagement.<Group>` | `em-` | `IExposure` | `ExposureManagement` |
| PCI ASV | `TenableCloudClient.PciAsv.<Group>` | `pci-` | `IPciAsv` | `PciAsv` |
| Identity Exposure | `TenableIdentityExposureClient.<Group>` | `ie-` | `IIdentityExposure` | `IdentityExposure` |
| Enclave (Container Security and platform) | `TenableEnclaveClient.<Group>` | `enclave-` | `IEnclave` | `Enclave` |
| Downloads | `TenableDownloadsClient.<Group>` | `downloads-` | `IDownloads` | `Downloads` |

All five clients share one core (`TenableClientBase`, `TenableClientOptions`, `Handlers/`, `Serialization/`, the
exceptions and the error mapper): authentication headers, retries, read-only mode and error mapping are already done.

## Source of truth

- `docs/endpoints/<prefix>-<tag>.md` lists every operation of one OpenAPI tag, one row per path and method, generated
  from Tenable's OpenAPI definitions. The definitions themselves are **not** committed (their licence does not allow
  it); the lead gives you their absolute path. Read the operation in the definition (parameters, request body and its
  content type, response schema and examples) before writing it, and the page at
  `https://developer.tenable.com/reference/<operationId>` when the definition is thin.
- When an operation is implemented, fill its row: `Client method` = `` `IInterface.Method` `` (several, comma-separated,
  when more than one method serves the operation), `Test` = `` `TestClass.TestMethod` `` of the unit test that pins its
  request. `InventoryTests` checks that:
  - each named method exists and its verb and path match the row. The path is compared literally, apart from leading
    and trailing slashes, the query string and placeholder names (`{id}` and `{scan_id}` match). A placeholder never
    stands for a literal segment.
  - each named test exists, and every Refit method in the library appears in some row.
  - every non-deprecated row of a category not listed in `docs/pending-categories.txt` is filled.
- Rows marked `(deprecated)` are **not** implemented.
- Remove your category's line from `docs/pending-categories.txt` once every non-deprecated row is filled.
- If the definition is wrong (a missing parameter, a body that does not match the example), follow the example and
  Tenable's documentation page, say what you did in the method's XML `<remarks>`, and tell the lead in your report.

## What you may edit

Each category agent works only in its own files:

- `Tenable.Api/<Folder>/Interfaces/I<Prefix><Family>.cs` (new files)
- `Tenable.Api/<Folder>/Models/` (new files; see the namespace rule below)
- the client partial for your groups: `Tenable.Api/Tenable<X>Client.<Category>.cs` for ASM, Identity Exposure, Enclave
  and Downloads, or `Tenable.Api/<Folder>/<Folder>Api.<Category>.cs` for a cloud product (new files)
- your product's read-only allow-list, `Tenable.Api/<Folder>/<Folder>ReadOnlyPosts.cs` (and `TenableAsmClientOptions`'
  regex for ASM): add one alternative per POST that only reads (a search, a list or count with a filter body, an export
  request). Agents sharing a product each add their own alternatives; the lead combines them when merging. In the same
  file, list every **GET that changes something** (sends a test message, generates or replaces a certificate or key,
  triggers a job) in `SideEffectGets` (`SideEffectGets()` in `TenableAsmClientOptions` for ASM): a read-only client
  refuses those like writes, and lets every other GET through.
- `Tenable.Api.Test/<Folder>/` and, if needed, `Tenable.Api.Test/Support/<Folder><Category>TestKit.cs`
- `Tenable.Api.IntegrationTest/<Folder>/`
- the rows of your `docs/endpoints` files, and their lines in `docs/pending-categories.txt`

Do **not** edit the core: the clients' main files, the options classes (except the ASM regex), `TenableJson.cs`, the
exceptions and error mapper, `Handlers/`, `Serialization/`, `Models/` at the root, the shared test `Support/` files or
`Core/` tests. If you need a core change (a converter, a shared model, a new formatter), stop and ask the lead, saying
exactly what and why.

## Layout and naming

- Interfaces in `Tenable.Api.<Folder>.Interfaces`, named `I<Prefix><Family>` (`IVmScans`, `IPlatformUsers`,
  `IWasScans`, `IIdentityExposureDeviances`). **Interface names are unique across the whole library.**
- Models in `Tenable.Api.<Folder>.Models`, one public type per file, except **Platform**, which two agents share:
  Platform models go in `Tenable.Api.Platform.Models.<Category>` (for example `Tenable.Api.Platform.Models.AccessControl`).
  Model names are unique within their namespace. Never name a namespace segment `System`, and never give a type the
  same name as its namespace's last segment.
- **Client properties:** one line per interface, with an XML summary, in your partial:
  - `public IAsmSources Sources => field ??= For<IAsmSources>();` (ASM, Identity Exposure, Enclave, Downloads)
  - `public IVmScans Scans => field ??= Client.For<IVmScans>();` (cloud products, in `<Folder>Api.<Category>.cs`)

  Property names drop the prefix and must be unique within their client or product group.
- A model one category returns and another owns (an asset, a scanner, a user) belongs to the owning category. If you
  need it before the owner exists, write it where the owner will put it, with the owner's name, and list it in your
  report.

## Interface methods

- Refit attribute paths are the definition's path without the leading slash: `[Get("scans/{scan_id}")]`,
  `[Post("api/profiles/{profileId}/checkers")]`. Keep a trailing slash only where the definition has one. The client
  appends them to its base URL (which may carry a prefix, such as ASM's `api/1.0/`).
- Every method returns `Task` or `Task<T>`, takes a **required** `CancellationToken cancellationToken` last, and has
  **no optional parameters** (Sonar S2360). Optional query parameters travel in one nullable options object
  (`[Query] XListOptions? options`, each property with `[AliasAs("wire_name")]`; callers pass `null`); optional body
  fields in the request model. A required scalar query parameter is a plain parameter with `[AliasAs("wire_name")]`.
  A list in a query or form is sent one parameter per item (`ids=1&ids=2`), OpenAPI's default; where the definition
  declares `explode: false`, mark the property `[Query(CollectionFormat.Csv)]` (`ids=1,2`).
- Path IDs are the definition's type (`int`, `long`, `string`, `Guid`), named in camelCase in C# and matched to the
  attribute's braces (`[Get("scans/{scanId}")] ... (int scanId, ...)` with the row `scans/{scan_id}` is fine).
  Refit escapes a path value as one segment (`a/b` becomes `a%2Fb`).
- Bodies:
  - JSON: `[Body] XRequest request`.
  - `application/x-www-form-urlencoded`: `[Body(BodySerializationMethod.UrlEncoded)] XRequest request`, with
    `[AliasAs("wire")]` **and** `[JsonPropertyName("wire")]` on each property (see `TagCreateRequest`).
  - `multipart/form-data` (file uploads): derive from `TenableMultipartRequest`; a file is a `TenableFile` property.
- Standard shapes for a resource `X` (adapt to what the definition documents): `ListAsync`, `GetAsync`, `CreateAsync`,
  `UpdateAsync`, `DeleteAsync`, and one method per action named for it (`LaunchAsync`, `PauseAsync`, `ExportAsync`).
  Return the documented response model; an operation documented with no body returns `Task`.
- Responses that are not JSON (CSV, PDF, Nessus files, export chunks streamed as files): `Task<HttpContent>` for a
  download the caller reads and disposes, `Task<string>` for small text. **Never** return `HttpResponseMessage` or
  `ApiResponse<T>`: they bypass the error mapping.
- Paging differs by product (`offset`/`limit` with a `pagination` or `total` envelope in the cloud, `page`/`perPage` in
  Identity Exposure). Put a product's shared envelope and list options in its `Models` folder once, and reuse them. Do
  not write paging loops in interfaces.
- XML documentation on every public member: what the operation does, the verb and path in `<c>...</c>`, required
  permissions, side effects, and anything surprising.

## Request models

- A plain class with `[JsonPropertyName("wire_name")]` on **every** property. Documented required fields use the C#
  `required` modifier; everything else is nullable and omitted when `null`. Booleans `bool?`, numbers
  `int?`/`long?`/`double?`, timestamps `DateTimeOffset?` (written as UTC ISO 8601), dates `DateOnly?`, enums by
  `[JsonStringEnumMemberName]`, lists `IReadOnlyList<T>?`. Free-form values (`any` in the definition) are `JsonElement?`.

## Response models

- `[JsonPropertyName("wire")]` on every property. IDs as the definition types them; counts `int?`/`long?`; booleans
  `bool?`; timestamps `DateTimeOffset?` (the shared options read ISO text, ISO without an offset as UTC, and epoch
  seconds); lists `IReadOnlyList<T>` defaulting to `[]` (a JSON `null` keeps the default); strings `string?`.
  `TenableJson.Options` already reads loose types (`"1"`, `"true"`, `""`, quoted numbers), so do not add converters.
- Enums only for small closed sets, first member `Unknown = 0`, the rest with `[JsonStringEnumMemberName("wire")]`
  (unrecognised values read as `Unknown`). Prefer `string` for open or growing sets (plugin families, severities
  spelled several ways, asset types).
- Large objects: model the documented and commonly used fields. Where the definition lists dozens of optional fields,
  model them all; a property the definition does not document is not invented.

## Tests (Tenable.Api.Test, xUnit v3 + AwesomeAssertions)

- One test class per interface: `Tenable.Api.Test/<Folder>/<Interface without I>Tests.cs`, split into partial files
  when it grows (Codacy grades a file down past about 40 total complexity or 300 lines).
- **Every operation** has a request test asserting the exact method, escaped path (with the base prefix), query and
  body. `CaptureAsync` also checks the client's authentication header:

  ```csharp
  var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.VulnerabilityManagement.Scans.GetAsync(5, ct), ScanJson);
  call.ShouldBe(HttpMethod.Get, "/scans/5");                                     // query "" and no body by default
  call.ShouldBe(HttpMethod.Post, "/scans", body: """{"name":"x"}""");             // JSON body, exact text
  call.ShouldBe(HttpMethod.Post, "/api/1.0/tag/create", body: "name=x", contentType: Form); // form body
  ```

  The ASM test base URL is `https://tenable.test/api/1.0/`; every other client's is `https://tenable.test/`. Assert a
  multipart body through `call.Parts`. JSON bodies use System.Text.Json's default escaping (`+` is `+`); avoid
  those characters in test data.
- Every response model has a mapping test asserting **every** modelled field, from the definition's example response
  (anonymise names, emails, IPs with RFC 5737 addresses, and keys). Use `TestClient.ReadAsync<TClient, T>`.
- Each interface has at least one error test: `TestClient.ShouldFailAsync<TClient>(call, status, body, expectedMessage)`.
- Each write, and each GET listed in `SideEffectGets`, is asserted refused by a read-only client
  (`ShouldBeRefusedWhenReadOnlyAsync<TClient>(call, method, path)`),
  and each read-only POST you allow-listed is asserted sent (`ReadWhenReadOnlyAsync<TClient, T>`).
- Shared JSON goes in constants or a `Support/<Folder><Category>TestKit.cs`, repeated assertions in helpers with
  group-specific names (never an extension named `ShouldBe`), so Codacy finds no duplication. No skipped tests
  (`failSkips`), no `Thread.Sleep`, no network.
- Line and branch coverage of what you add must be 100%.
- `InventoryTests` keeps rows, client methods, tests and pending categories in step; do not weaken it.
- Throwaway scripts and captured responses go under `temp/<your category>/` (git-ignored), never the shared scratchpad
  root, so parallel agents do not overwrite each other.

## Live verification (Tenable.Api.IntegrationTest)

- No Tenable tenant is available, so live tests are written but not run: say so in your report and record the
  operations as unit-verified only. Build the project anyway.
- Add read tests under `Tenable.Api.IntegrationTest/<Folder>/` with `[Collection(TenableTestGroup.Name)]` and
  `TenableFixture` (`fixture.Asm`, `fixture.Cloud`, `fixture.IdentityExposure`, `fixture.Enclave`, `fixture.Downloads`),
  all **read-only**. Cover the list and get operations, one or two tests per interface, reading an ID from a list
  before getting it.
- **Never** live: any write. These are customers' real tenants and cannot be reset. Unit tests only for every write,
  and especially for launching scans, agent and scanner changes, user and permission changes, licence and container
  changes, and deletions.
- Never print, log or commit credentials.

## Code quality

- Zero warnings (`TreatWarningsAsErrors`), XML docs on all public API, file-scoped namespaces, tabs, CRLF. Files written
  by tools are LF: run `dotnet format whitespace <project>` before building. Write C# with an editor tool, never a shell
  heredoc (it eats backslashes).
- Write it Codacy-clean first time: methods under 50 lines, cyclomatic complexity under 8, at most 8 parameters, no
  duplicated blocks (share request and response bases between create, update and read models of the same resource),
  no unused parameters, and no RFC 1918 or public IPs in tests (use 192.0.2.x, 198.51.100.x, 203.0.113.x).
- Build only the projects you touched: `dotnet build Tenable.Api.Test/Tenable.Api.Test.csproj`, then
  `dotnet test --project Tenable.Api.Test/Tenable.Api.Test.csproj --no-build` (exit code 0 = all passed).
  Run the whole unit suite, not a filter, before reporting, and confirm your new tests are in the count.
