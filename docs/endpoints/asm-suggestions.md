# Attack Surface Management: Suggestions

Client: `TenableAsmClient`. Source: the `asmcloudtenablecom-api-docs-oas3.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Suggestions`).

| Method | Path | Client method | Test |
|---|---|---|---|
| POST | `suggestions/accept` | `IAsmSuggestions.AcceptAsync` | `AsmSuggestionsTests.Accept_PostsIdsAndFilters` |
| POST | `suggestions/count` | `IAsmSuggestions.CountAsync` | `AsmSuggestionsTests.Count_PostsFilters` |
| POST | `suggestions/decline` | `IAsmSuggestions.DeclineAsync` | `AsmSuggestionsTests.Decline_PostsIds` |
| POST | `suggestions/list` | `IAsmSuggestions.ListAsync` | `AsmSuggestionsTests.List_PostsFiltersAndReadsSuggestions` |
