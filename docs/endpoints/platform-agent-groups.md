# Tenable Platform & Settings: Agent Groups

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agent Groups`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/null/agent-groups` | `IPlatformAgentGroups.ListAsync` | `PlatformAgentGroupsTests.List_GetsAndReadsGroups` |
| POST | `scanners/null/agent-groups` | `IPlatformAgentGroups.CreateAsync` | `PlatformAgentGroupsTests.Create_PostsName` |
| GET | `scanners/null/agent-groups/{group_id}` | `IPlatformAgentGroups.GetAsync` | `PlatformAgentGroupsTests.Get_SendsOptionsAndReadsAgents` |
| PUT | `scanners/null/agent-groups/{group_id}` | `IPlatformAgentGroups.RenameAsync` | `PlatformAgentGroupsTests.Rename_PutsNameAndReadsGroupsEnvelope` |
| DELETE | `scanners/null/agent-groups/{group_id}` | `IPlatformAgentGroups.DeleteAsync` | `PlatformAgentGroupsTests.Delete_DeletesGroup` |
| PUT | `scanners/null/agent-groups/{group_id}/agents/{agent_id}` | `IPlatformAgentGroups.AddAgentAsync` | `PlatformAgentGroupsTests.AddAgent_PutsMembership` |
| DELETE | `scanners/null/agent-groups/{group_id}/agents/{agent_id}` | `IPlatformAgentGroups.RemoveAgentAsync` | `PlatformAgentGroupsTests.RemoveAgent_DeletesMembership` |
