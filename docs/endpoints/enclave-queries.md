# Enclave Container Security: Queries

Client: `TenableEnclaveClient`. Source: the `enclave-container-security.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Queries`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `public/consec/api/v1/query/types` | `IEnclaveQueries.ListTypesAsync` | `EnclaveQueriesTests.ListTypes_ReadsTypes` |
| GET | `public/consec/api/v1/query/types/{typeName}` | `IEnclaveQueries.GetTypeAsync` | `EnclaveQueriesTests.GetType_EscapesNameAndReadsDefinition` |
