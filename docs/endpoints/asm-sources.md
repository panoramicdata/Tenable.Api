# Attack Surface Management: Sources

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Sources`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `source/{id}` | `IAsmSources.GetAsync` | `AsmSourcesTests.Get_PostsFiltersAndReadsPage` |
| POST | `source/{id}/delete` | `IAsmSources.DeleteAsync` | `AsmSourcesTests.Delete_PostsToSource` |
| POST | `source/add` | `IAsmSources.AddAsync` | `AsmSourcesTests.Add_PostsKeywordWithOptions` |
| POST | `source/asn/add` | `IAsmSources.AddAsnAsync` | `AsmSourcesTests.AddAsn_PostsAsn` |
| POST | `source/aws/add` | `IAsmSources.AddAwsAsync` | `AsmSourcesTests.AddAws_PostsKeyAndName` |
| POST | `source/azure/add` | `IAsmSources.AddAzureAsync` | `AsmSourcesTests.AddAzure_PostsKey` |
| POST | `source/cloudflare/add` | `IAsmSources.AddCloudflareAsync` | `AsmSourcesTests.AddCloudflare_PostsKeyAndZone` |
| POST | `source/ip/add` | `IAsmSources.AddIpAsync` | `AsmSourcesTests.AddIp_PostsIp` |
| POST | `source/tld/add` | `IAsmSources.AddTldAsync` | `AsmSourcesTests.AddTld_PostsTld` |
| GET | `sources` | `IAsmSources.ListAsync` | `AsmSourcesTests.List_ReadsSources` |
| POST | `sources/add` | `IAsmSources.AddManyAsync` | `AsmSourcesTests.AddMany_PostsKeywords` |
| POST | `sources/cloudflare/add` | `IAsmSources.AddCloudflareZonesAsync` | `AsmSourcesTests.AddCloudflareZones_PostsKey` |
| POST | `sources/delete` | `IAsmSources.DeleteManyAsync` | `AsmSourcesTests.DeleteMany_PostsIds` |
| POST | `sources/ip/add` | `IAsmSources.AddIpsAsync` | `AsmSourcesTests.AddIps_PostsRanges` |
