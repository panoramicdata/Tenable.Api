# Vulnerability Management: Remediation Goals

Client: `TenableCloudClient.VulnerabilityManagement`. Source: the `vulnerability-management.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Remediation Goals`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `remediation/goal` | `IVmRemediationGoals.CreateAsync` | `VmRemediationGoalsTests.Create_PostsGoal` |
| PATCH | `remediation/goal` | `IVmRemediationGoals.RemoveAsync` | `VmRemediationGoalsTests.Remove_PatchesRemoveOperation` |
| GET | `remediation/goal/{goaluuid}` | `IVmRemediationGoals.GetAsync` | `VmRemediationGoalsTests.Get_SendsFindingsTypeAndReadsGoal` |
| PUT | `remediation/goal/{goaluuid}` | `IVmRemediationGoals.UpdateAsync` | `VmRemediationGoalsTests.Update_PutsGoal` |
| POST | `remediation/goal/search` | `IVmRemediationGoals.SearchAsync` | `VmRemediationGoalsTests.Search_PostsCriteriaAndIsAllowedWhenReadOnly` |
