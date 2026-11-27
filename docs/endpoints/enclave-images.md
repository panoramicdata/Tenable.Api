# Enclave Container Security: Images

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Images`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/exports/sbom` | `IEnclaveImages.DownloadSbomAsync` | `EnclaveImagesTests.DownloadSbom_PostsRequestAndReturnsFile` |
| POST | `public/consec/api/v1/images/delete` | `IEnclaveImages.DeleteAsync` | `EnclaveImagesTests.Delete_PostsAssetIdsAndIsRefusedWhenReadOnly` |
| POST | `public/consec/api/v1/images/search` | `IEnclaveImages.SearchAsync` | `EnclaveImagesTests.Search_PostsQueryAndReadsImages` |
| POST | `public/consec/api/v1/images/search/count` | `IEnclaveImages.CountAsync` | `EnclaveImagesTests.Count_PostsQuery` |
| GET | `public/consec/api/v1/images/tags` | `IEnclaveImages.ListTagsAsync` | `EnclaveImagesTests.ListTags_ReadsTags` |
| GET | `public/consec/api/v1/source-tree` | `IEnclaveImages.GetSourceTreeAsync` | `EnclaveImagesTests.GetSourceTree_SendsGridAndReadsSources` |
