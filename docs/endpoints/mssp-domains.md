# MSSP: Domains

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Domains`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/domains` | `IMsspDomains.ListAsync` | `MsspDomainsTests.List_ReadsBothDocumentedLists` |
| POST | `mssp/domains` | `IMsspDomains.AddAsync` | `MsspDomainsTests.Add_PostsDomainAndActivationCode` |
| GET | `mssp/domains/account/{account_uuid}` | `IMsspDomains.GetAsync` | `MsspDomainsTests.Get_ReadsDomainDetails` |
| PUT | `mssp/domains/account/{account_uuid}` | `IMsspDomains.UpdateAsync` | `MsspDomainsTests.Update_PutsStatusAndType` |
| POST | `mssp/domains/verifyDomain` | `IMsspDomains.SendActivationCodeAsync` | `MsspDomainsTests.SendActivationCode_PostsDomainAndReadsMessage` |
