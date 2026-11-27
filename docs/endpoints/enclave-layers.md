# Enclave Container Security: Layers

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Layers`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `public/consec/api/v1/layers/search` | `IEnclaveLayers.SearchAsync` | `EnclaveLayersTests.Search_PostsQueryAndReadsLayers` |
| POST | `public/consec/api/v1/layers/search/count` | `IEnclaveLayers.CountAsync` | `EnclaveLayersTests.Search_PostsQueryAndReadsLayers` |
