# MSSP: Logos

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Logos`).

| Method | Path | Client method | Test |
|---|---|---|---|
| PUT | `mssp/accounts/logos` | `IMsspLogos.AssignAsync` | `MsspLogosTests.Assign_PutsLogoAndAccounts` |
| GET | `mssp/logos` | `IMsspLogos.ListAsync` | `MsspLogosTests.List_ReadsLogos` |
| POST | `mssp/logos` | `IMsspLogos.CreateAsync` | `MsspLogosTests.Create_PostsMultipartFileAndName` |
| GET | `mssp/logos/{logo_uuid}` | `IMsspLogos.GetAsync` | `MsspLogosTests.Get_ReadsLogo` |
| PATCH | `mssp/logos/{logo_uuid}` | `IMsspLogos.UpdateAsync` | `MsspLogosTests.Update_PatchesMultipartFileAndName` |
| DELETE | `mssp/logos/{logo_uuid}` | `IMsspLogos.DeleteAsync` | `MsspLogosTests.Delete_DeletesLogo` |
| GET | `mssp/logos/{logo_uuid}/logo.base64` | `IMsspLogos.DownloadBase64Async` | `MsspLogosTests.DownloadBase64_ReturnsTheDataUri` |
| GET | `mssp/logos/{logo_uuid}/logo.png` | `IMsspLogos.DownloadPngAsync` | `MsspLogosTests.DownloadPng_ReturnsTheFile` |
