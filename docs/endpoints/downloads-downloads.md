# Downloads: Downloads

Client: `TenableDownloadsClient`. Source: the `downloads-api.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Downloads`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `pages` | `IDownloadsPages.ListAsync` | `DownloadsPagesTests.List_ReadsPages` |
| GET | `pages/{slug}` | `IDownloadsPages.GetFilesAsync` | `DownloadsPagesTests.GetFiles_ReadsReleases` |
| GET | `pages/{slug}/files/{file}` | `IDownloadsPages.DownloadAsync` | `DownloadsPagesTests.Download_ReturnsFile` |
