# Web App Scanning: Templates

Client: `TenableCloudClient.WebAppScanning`. Source: the `web-app-scanning.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Templates`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `was/v2/templates` | `IWasTemplates.ListAsync` | `WasTemplatesTests.List_SendsPagingAndReadsTemplates` |
| GET | `was/v2/templates/{template_id}` | `IWasTemplates.GetAsync` | `WasTemplatesTests.Get_ReadsTemplate` |
| GET | `was/v2/user-templates/{user_template_id}` | `IWasTemplates.GetUserTemplateAsync` | `WasTemplatesTests.GetUserTemplate_ReadsTemplate` |
| PUT | `was/v2/user-templates/{user_template_id}` | `IWasTemplates.UpdateUserTemplateAsync` | `WasTemplatesTests.UpdateUserTemplate_PutsEveryField` |
| DELETE | `was/v2/user-templates/{user_template_id}` | `IWasTemplates.DeleteUserTemplateAsync` | `WasTemplatesTests.DeleteUserTemplate_DeletesTemplate` |
| POST | `was/v2/user-templates/search` | `IWasTemplates.SearchUserTemplatesAsync` | `WasTemplatesTests.SearchUserTemplates_PostsFilterAndIsAllowedWhenReadOnly` |
