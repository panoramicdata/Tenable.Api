# Attack Surface Management: Subscriptions

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Subscriptions`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `smartfolder/{id}` | `IAsmSubscriptions.GetAssetsAsync` | `AsmSubscriptionsTests.GetAssets_ReadsPage` |
| POST | `smartfolder/{id}/delete` | `IAsmSubscriptions.DeleteAsync` | `AsmSubscriptionsTests.Delete_PostsToSubscription` |
| POST | `smartfolder/{id}/edit` | `IAsmSubscriptions.UpdateAsync` | `AsmSubscriptionsTests.Update_PostsChanges` |
| GET | `smartfolder/{id}/history` | `IAsmSubscriptions.GetHistoryAsync` | `AsmSubscriptionsTests.GetHistory_ReadsDays` |
| GET | `smartfolder/{id}/recent` | `IAsmSubscriptions.GetRecentAssetsAsync` | `AsmSubscriptionsTests.GetRecentAssets_SendsPaging` |
| POST | `smartfolder/create` | `IAsmSubscriptions.CreateAsync` | `AsmSubscriptionsTests.Create_PostsSubscription` |
| GET | `smartfolders` | `IAsmSubscriptions.ListAsync` | `AsmSubscriptionsTests.List_ReadsSubscriptions` |
| POST | `smartfolders/bulkdelete` | `IAsmSubscriptions.DeleteManyAsync` | `AsmSubscriptionsTests.DeleteMany_PostsIds` |
| POST | `smartfolders/bulkedit` | `IAsmSubscriptions.UpdateManyAsync` | `AsmSubscriptionsTests.UpdateMany_PostsNotifications` |
