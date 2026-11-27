# Tenable Platform & Settings: Agent Tasks

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agent Tasks`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/null/agent-groups/{group_id}/agents/_bulk/{task_uuid}` | | |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/add` | | |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/directive` | | |
| POST | `scanners/null/agent-groups/{group_id}/agents/_bulk/remove` | | |
| GET | `scanners/null/agents/_bulk/{task_uuid}` | | |
| POST | `scanners/null/agents/_bulk/addToNetwork` | | |
| POST | `scanners/null/agents/_bulk/assignToProfile` | | |
| POST | `scanners/null/agents/_bulk/directive` | | |
| POST | `scanners/null/agents/_bulk/removeFromNetwork` | | |
| POST | `scanners/null/agents/_bulk/unlink` | | |
