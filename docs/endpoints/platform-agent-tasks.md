# Tenable Platform & Settings: Agent Tasks

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agent Tasks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/null/agent-groups/{group_id}/agents/_bulk/{task_uuid}` | `IPlatformAgentTasks.GetGroupTaskAsync` | `PlatformAgentTasksTests.GetGroupTask_GetsAndReadsStatus` |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/add` | `IPlatformAgentTasks.AddToGroupAsync` | `PlatformAgentTasksTests.AddToGroup_PostsSelection` |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/directive` | `IPlatformAgentTasks.SendGroupDirectiveAsync` | `PlatformAgentTasksTests.SendGroupDirective_PostsSelectionAndDirective` |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/remove` | `IPlatformAgentTasks.RemoveFromGroupAsync` | `PlatformAgentTasksTests.RemoveFromGroup_PostsSelection` |
| GET | `scanners/null/agents/_bulk/{task_uuid}` | `IPlatformAgentTasks.GetTaskAsync` | `PlatformAgentTasksTests.GetTask_GetsStatus` |
| POST | `scanners/null/agents/_bulk/addToNetwork` | `IPlatformAgentTasks.AddToNetworkAsync` | `PlatformAgentTasksTests.AddToNetwork_PostsNetworkAndFilters` |
| POST | `scanners/null/agents/_bulk/assignToProfile` | `IPlatformAgentTasks.AssignToProfileAsync` | `PlatformAgentTasksTests.AssignToProfile_PostsProfileOrNone` |
| POST | `scanners/null/agents/_bulk/directive` | `IPlatformAgentTasks.SendDirectiveAsync` | `PlatformAgentTasksTests.SendDirective_PostsSelectionAndDirective` |
| POST | `scanners/null/agents/_bulk/removeFromNetwork` | `IPlatformAgentTasks.RemoveFromNetworkAsync` | `PlatformAgentTasksTests.RemoveFromNetwork_PostsNetwork` |
| POST | `scanners/null/agents/_bulk/unlink` | `IPlatformAgentTasks.UnlinkAsync` | `PlatformAgentTasksTests.Unlink_PostsSelection` |
