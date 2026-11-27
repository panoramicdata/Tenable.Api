# Tenable Platform & Settings: Agents

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agents`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `agents/safe-mode-summary` | `IPlatformAgents.GetSafeModeSummaryAsync` | `PlatformAgentsTests.GetSafeModeSummary_GetsAndReadsCounts` |
| GET | `scanners/null/agent-groups/{agent_group_id}/agents` | `IPlatformAgents.ListByGroupAsync` | `PlatformAgentsTests.ListByGroup_SendsOptionsAndReadsAgents` |
| GET | `scanners/null/agents` | `IPlatformAgents.ListAsync` | `PlatformAgentsTests.List_GetsAgents` |
| GET | `scanners/null/agents/{agent_id}` | `IPlatformAgents.GetAsync` | `PlatformAgentsTests.Get_GetsAndReadsAgent` |
| PATCH | `scanners/null/agents/{agent_id}` | `IPlatformAgents.RenameAsync` | `PlatformAgentsTests.Rename_PatchesName` |
| DELETE | `scanners/null/agents/{agent_id}` | `IPlatformAgents.UnlinkAsync` | `PlatformAgentsTests.Unlink_DeletesAgent` |
| POST | `scanners/null/agents/{agent_id}/directives` | `IPlatformAgents.SendDirectiveAsync` | `PlatformAgentsTests.SendDirective_PostsRestartAndReadsInstruction` |
