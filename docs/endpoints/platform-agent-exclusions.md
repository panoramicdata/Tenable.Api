# Tenable Platform & Settings: Agent Exclusions

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agent Exclusions`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/null/agents/exclusions` | `IPlatformAgentExclusions.ListAsync` | `PlatformAgentExclusionsTests.List_GetsAndReadsExclusions` |
| POST | `scanners/null/agents/exclusions` | `IPlatformAgentExclusions.CreateAsync` | `PlatformAgentExclusionsTests.Create_PostsExclusion` |
| GET | `scanners/null/agents/exclusions/{exclusion_id}` | `IPlatformAgentExclusions.GetAsync` | `PlatformAgentExclusionsTests.Get_GetsExclusion` |
| PUT | `scanners/null/agents/exclusions/{exclusion_id}` | `IPlatformAgentExclusions.UpdateAsync` | `PlatformAgentExclusionsTests.Update_PutsExclusion` |
| DELETE | `scanners/null/agents/exclusions/{exclusion_id}` | `IPlatformAgentExclusions.DeleteAsync` | `PlatformAgentExclusionsTests.Delete_DeletesExclusion` |
