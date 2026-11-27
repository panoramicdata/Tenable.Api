# Tenable Platform & Settings: Cloud Connectors

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Cloud Connectors`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `settings/connectors` | `IPlatformCloudConnectors.ListAsync` | `PlatformCloudConnectorsTests.List_SendsOptionsAndReadsConnectors` |
| POST | `settings/connectors` | `IPlatformCloudConnectors.CreateAsync` | `PlatformCloudConnectorsTests.Create_PostsConnector` |
| GET | `settings/connectors/{connector_id}` | `IPlatformCloudConnectors.GetAsync` | `PlatformCloudConnectorsTests.GetUpdateDeleteAndImport_AddressConnector` |
| PUT | `settings/connectors/{connector_id}` | `IPlatformCloudConnectors.UpdateAsync` | `PlatformCloudConnectorsTests.GetUpdateDeleteAndImport_AddressConnector` |
| DELETE | `settings/connectors/{connector_id}` | `IPlatformCloudConnectors.DeleteAsync` | `PlatformCloudConnectorsTests.GetUpdateDeleteAndImport_AddressConnector` |
| POST | `settings/connectors/{connector_id}/import` | `IPlatformCloudConnectors.ImportAsync` | `PlatformCloudConnectorsTests.GetUpdateDeleteAndImport_AddressConnector` |
| POST | `settings/connectors/aws/cloudtrails` | `IPlatformCloudConnectors.ListCloudTrailsAsync` | `PlatformCloudConnectorsTests.ListCloudTrails_PostsAccountAndIsAllowedWhenReadOnly` |
| GET | `settings/connectors/azure-fa/{connector_id}/arm-template` | `IPlatformCloudConnectors.GetArmTemplateAsync` | `PlatformCloudConnectorsTests.GetArmTemplate_ReadsJson` |
| POST | `settings/connectors/cloudformation-template` | `IPlatformCloudConnectors.GetCloudFormationTemplateAsync` | `PlatformCloudConnectorsTests.GetCloudFormationTemplate_PostsRequestAndIsAllowedWhenReadOnly` |
