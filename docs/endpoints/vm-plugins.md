# Vulnerability Management: Plugins

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Plugins`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `plugins/families` | `IVmPlugins.ListFamiliesAsync` | `VmPluginsTests.ListFamilies_SendsAllAndMapsEveryField` |
| POST | `plugins/families/_byName` | `IVmPlugins.GetFamilyByNameAsync` | `VmPluginsTests.GetFamilyByName_PostsNameAndIsAllowedWhenReadOnly` |
| GET | `plugins/families/{id}` | `IVmPlugins.GetFamilyAsync` | `VmPluginsTests.GetFamily_GetsFamilyAndMapsEveryField` |
| GET | `plugins/plugin` | `IVmPlugins.ListAsync` | `VmPluginsTests.List_SendsDateAndPagingAndMapsEveryField` |
| GET | `plugins/plugin/{id}` | `IVmPlugins.GetAsync` | `VmPluginsTests.Get_GetsPluginAndMapsEveryField` |
