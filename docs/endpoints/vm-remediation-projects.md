# Vulnerability Management: Remediation Projects

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Remediation Projects`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `remediation` | `IVmRemediationProjects.CreateAsync` | `VmRemediationProjectsTests.Create_PostsProject` |
| PATCH | `remediation` | `IVmRemediationProjects.RemoveAsync` | `VmRemediationProjectsTests.Remove_PatchesRemoveOperation` |
| GET | `remediation/{projectUuid}` | `IVmRemediationProjects.GetAsync` | `VmRemediationProjectsTests.Get_SendsFindingsTypeAndMapsEveryField` |
| PUT | `remediation/{projectUuid}` | `IVmRemediationProjects.UpdateAsync` | `VmRemediationProjectsTests.Update_PutsProject` |
| POST | `remediation/search` | `IVmRemediationProjects.SearchAsync` | `VmRemediationProjectsTests.Search_PostsCriteriaAndIsAllowedWhenReadOnly` |
