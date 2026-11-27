# Attack Surface Management: Text Records

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Text Records`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `txt-records/search` | `IAsmTxtRecords.SearchAsync` | `AsmTxtRecordsTests.Search_PostsFiltersAndReadsRecords` |
