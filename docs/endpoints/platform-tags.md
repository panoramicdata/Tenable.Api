# Tenable Platform & Settings: Tags

Client: `TenableCloudClient.Platform`. Source: the `tenable-platform-settings.json` OpenAPI definition at https://developer.tenable.com/reference/navigate (tag `Tags`).

| Method | Path | Client method | Test |
|---|---|---|---|
| GET | `tags/assets/{asset_uuid}/assignments` | `IPlatformTags.ListAssetTagsAsync` | `PlatformTagsTests.ListAssetTags_ReadsTags` |
| POST | `tags/assets/assignments` | `IPlatformTags.AssignAsync` | `PlatformTagsTests.Assign_PostsAssetsAndTags` |
| GET | `tags/assets/filters` | `IPlatformTags.ListAssetFiltersAsync` | `PlatformTagsTests.ListAssetFilters_ReadsFilters` |
| GET | `tags/categories` | `IPlatformTags.ListCategoriesAsync` | `PlatformTagsTests.ListCategories_SendsOptionsAndReadsCategories` |
| POST | `tags/categories` | `IPlatformTags.CreateCategoryAsync` | `PlatformTagsTests.CreateAndUpdateCategory_SendCategory` |
| GET | `tags/categories/{tag_category_uuid}` | `IPlatformTags.GetCategoryAsync` | `PlatformTagsTests.GetAndDeleteCategory_AddressCategory` |
| PUT | `tags/categories/{tag_category_uuid}` | `IPlatformTags.UpdateCategoryAsync` | `PlatformTagsTests.CreateAndUpdateCategory_SendCategory` |
| DELETE | `tags/categories/{tag_category_uuid}` | `IPlatformTags.DeleteCategoryAsync` | `PlatformTagsTests.GetAndDeleteCategory_AddressCategory` |
| GET | `tags/values` | `IPlatformTags.ListValuesAsync` | `PlatformTagsTests.ListValues_SendsOptionsAndReadsValues` |
| POST | `tags/values` | `IPlatformTags.CreateValueAsync` | `PlatformTagsTests.CreateValue_PostsValueAndFilters` |
| GET | `tags/values/{tag_value_uuid}` | `IPlatformTags.GetValueAsync` | `PlatformTagsTests.GetUpdateAndDeleteValue_AddressValue` |
| PUT | `tags/values/{tag_value_uuid}` | `IPlatformTags.UpdateValueAsync` | `PlatformTagsTests.GetUpdateAndDeleteValue_AddressValue` |
| DELETE | `tags/values/{tag_value_uuid}` | `IPlatformTags.DeleteValueAsync` | `PlatformTagsTests.GetUpdateAndDeleteValue_AddressValue` |
| GET | `tags/values/{tag_value_uuid}/exclusions` | `IPlatformTags.ListExclusionsAsync` | `PlatformTagsTests.ListExclusions_SendsOptionsAndReadsExclusions` |
| POST | `tags/values/delete-requests` | `IPlatformTags.DeleteValuesAsync` | `PlatformTagsTests.DeleteValues_PostsUuids` |
