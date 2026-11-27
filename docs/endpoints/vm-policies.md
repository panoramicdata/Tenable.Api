# Vulnerability Management: Policies

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Policies`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `policies` | `IVmPolicies.ListAsync` | `VmPoliciesTests.List_GetsPoliciesAndMapsEveryField` |
| POST | `policies` | `IVmPolicies.CreateAsync` | `VmPoliciesTests.Create_PostsTemplateAndSettingsAndMapsEveryField` |
| GET | `policies/{policy_id}` | `IVmPolicies.GetAsync` | `VmPoliciesTests.Get_GetsPolicyAndMapsEveryField` |
| PUT | `policies/{policy_id}` | `IVmPolicies.UpdateAsync` | `VmPoliciesTests.Update_PutsChanges` |
| DELETE | `policies/{policy_id}` | `IVmPolicies.DeleteAsync` | `VmPoliciesTests.Delete_DeletesPolicy` |
| POST | `policies/{policy_id}/copy` | `IVmPolicies.CopyAsync` | `VmPoliciesTests.Copy_PostsAndMapsEveryField` |
| GET | `policies/{policy_id}/export` | `IVmPolicies.ExportAsync` | `VmPoliciesTests.Export_GetsNessusFile` |
| POST | `policies/import` | `IVmPolicies.ImportAsync` | `VmPoliciesTests.Import_PostsFileAndMapsEveryField` |
