# Identity Exposure: Email Notifiers

Client: `TenableIdentityExposureClient`. Source: the `identity-exposure.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Email Notifiers`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `api/email-notifiers` | `IIdentityExposureEmailNotifiers.ListAsync` | `IdentityExposureEmailNotifiersTests.List_SendsGetAndReadsNotifiers` |
| POST | `api/email-notifiers` | `IIdentityExposureEmailNotifiers.CreateAsync` | `IdentityExposureEmailNotifiersTests.Create_PostsArrayOfNotifiers` |
| GET | `api/email-notifiers/{id}` | `IIdentityExposureEmailNotifiers.GetAsync` | `IdentityExposureEmailNotifiersTests.Get_SendsIdAndReadsNotifier` |
| PATCH | `api/email-notifiers/{id}` | `IIdentityExposureEmailNotifiers.UpdateAsync` | `IdentityExposureEmailNotifiersTests.Update_PatchesOnlyTheGivenFields` |
| DELETE | `api/email-notifiers/{id}` | `IIdentityExposureEmailNotifiers.DeleteAsync` | `IdentityExposureEmailNotifiersTests.Delete_SendsDelete` |
| POST | `api/email-notifiers/test-message` | `IIdentityExposureEmailNotifiers.SendTestAsync` | `IdentityExposureEmailNotifiersTests.SendTest_PostsUnsavedSettings` |
| GET | `api/email-notifiers/test-message/{id}` | `IIdentityExposureEmailNotifiers.SendSavedTestAsync` | `IdentityExposureEmailNotifiersTests.SendSavedTest_SendsGet` |
