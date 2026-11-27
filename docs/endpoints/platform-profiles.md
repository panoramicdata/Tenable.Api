# Tenable Platform & Settings: Profiles

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Profiles`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `sensors/profiles/{sensor_type}` | `IPlatformSensorProfiles.ListAsync` | `PlatformSensorProfilesTests.List_ReadsProfiles` |
| POST | `sensors/profiles/{sensor_type}` | `IPlatformSensorProfiles.CreateAsync` | `PlatformSensorProfilesTests.Create_PostsProfile` |
| GET | `sensors/profiles/{sensor_type}/{profile_uuid}` | `IPlatformSensorProfiles.GetAsync` | `PlatformSensorProfilesTests.Get_ReadsProfile` |
| PUT | `sensors/profiles/{sensor_type}/{profile_uuid}` | `IPlatformSensorProfiles.UpdateAsync` | `PlatformSensorProfilesTests.Update_PutsProfile` |
| DELETE | `sensors/profiles/{sensor_type}/{profile_uuid}` | `IPlatformSensorProfiles.DeleteAsync` | `PlatformSensorProfilesTests.Delete_ReadsTask` |
| POST | `sensors/profiles/{sensor_type}/{profile_uuid}/clone` | `IPlatformSensorProfiles.CloneAsync` | `PlatformSensorProfilesTests.Clone_PostsNameAndDescription` |
| GET | `sensors/profiles/feed_versions` | `IPlatformSensorProfiles.ListFeedVersionsAsync` | `PlatformSensorProfilesTests.ListFeedVersions_ReadsPluginSets` |
