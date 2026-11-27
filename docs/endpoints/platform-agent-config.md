# Tenable Platform & Settings: Agent Config

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Agent Config`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `scanners/null/agents/config` | `IPlatformAgentConfig.GetAsync` | `PlatformAgentConfigTests.Get_GetsAndReadsConfig` |
| PUT | `scanners/null/agents/config` | `IPlatformAgentConfig.UpdateAsync` | `PlatformAgentConfigTests.Update_PutsOnlyTheSettingsGiven` |
