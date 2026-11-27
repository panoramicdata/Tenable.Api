# MSSP: Accounts

Client: `TenableCloudClient.Mssp`. Source: the `mssp.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Accounts`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `mssp/accounts` | `IMsspAccounts.ListAsync` | `MsspAccountsTests.List_SendsFiltersAndReadsAccounts` |
| GET | `mssp/accounts/{account_uuid}` | `IMsspAccounts.GetAsync` | `MsspAccountsTests.Get_ReadsAccount` |
| GET | `mssp/accounts/{account_uuid}/domains` | `IMsspAccounts.ListDomainsAsync` | `MsspAccountsTests.ListDomains_ReadsLabelsAndValues` |
| POST | `mssp/accounts/eval (deprecated)` | | |
| POST | `mssp/accounts/quote` | `IMsspAccounts.CreateQuoteAsync` | `MsspAccountsTests.CreateQuote_PostsEveryField` |
| POST | `mssp/accounts/v2/eval` | `IMsspAccounts.CreateEvaluationAsync` | `MsspAccountsTests.CreateEvaluation_PostsEveryField` |
