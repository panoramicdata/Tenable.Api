# Attack Surface Management: Export

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Export`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `assets/export/csv` | `IAsmExports.ExportAssetsCsvAsync` | `AsmExportsTests.ExportAssets_PostsRequestForEachFormat` |
| POST | `assets/export/json` | `IAsmExports.ExportAssetsJsonAsync` | `AsmExportsTests.ExportAssets_PostsRequestForEachFormat` |
| POST | `assets/export/xlsx` | `IAsmExports.ExportAssetsXlsxAsync` | `AsmExportsTests.ExportAssets_PostsRequestForEachFormat` |
| POST | `export/download` | `IAsmExports.DownloadAsync` | `AsmExportsTests.Download_PostsTokenFormAndReturnsFile` |
| POST | `sources/export/csv` | `IAsmExports.ExportSourcesCsvAsync` | `AsmExportsTests.ExportSources_PostsNoBody` |
| POST | `sources/export/xlsx` | `IAsmExports.ExportSourcesXlsxAsync` | `AsmExportsTests.ExportSources_PostsNoBody` |
