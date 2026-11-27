using System.Net;
using Tenable.Api.WebAppScanning.Models;
using static Tenable.Api.Test.Support.RecordedCallAssertions;
using static Tenable.Api.Test.WebAppScanning.WasSettingsTestData;
using static Tenable.Api.Test.WebAppScanning.WasTestData;

namespace Tenable.Api.Test.WebAppScanning;

public class WasTemplatesTests
{
	private static readonly Guid TemplateId = Guid.Parse("bbbbbbbb-cccc-4ddd-8eee-ffffffffffff");

	private static readonly Guid UserTemplateId = Guid.Parse("99999999-aaaa-4bbb-8ccc-dddddddddddd");

	private const string UserTemplatePath = "/was/v2/user-templates/99999999-aaaa-4bbb-8ccc-dddddddddddd";

	private const string GrantJson = """{"entity":"group","entity_id":"77777777-8888-4999-8aaa-bbbbbbbbbbbb","level":"view"}""";

	private static readonly string TemplateJson = $$$"""
		{"template_id": "bbbbbbbb-cccc-4ddd-8eee-ffffffffffff", "name": "Basic Scan", "description": "A basic scan", "plugin_state": "locked",
		"scanner_types": ["scanner", "cloud_group"], "settings": {{{SettingsJson}}},
		"plugins": [{"plugin_id": 98000, "name": "SQL Injection", "family": "Injection", "policy": ["api", "basic"]}]}
		""";

	private static readonly string UserTemplateJson = $$$"""
		{"user_template_id": "99999999-aaaa-4bbb-8ccc-dddddddddddd", "container_id": "container-1", "template_id": "bbbbbbbb-cccc-4ddd-8eee-ffffffffffff",
		"template_name": "Basic Scan", "name": "Mine", "description": "My template", "owner_id": "aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee",
		"default_permissions": "no_access", "user_permissions": "configure", "results_visibility": "dashboard", "permissions": [{{{GrantJson}}}],
		"is_shared": true, "created_at": "2026-11-01T10:00:00Z", "updated_at": "2026-11-01T11:00:00Z", "settings": {{{SettingsJson}}},
		"additional_properties": {"team": "web"}}
		""";

	private static WasPermissionGrant Grant() => new() { Entity = "group", EntityId = Guid.Parse("77777777-8888-4999-8aaa-bbbbbbbbbbbb"), Level = "view" };

	private static WasUserTemplate ExpectedUserTemplate() => new()
	{
		UserTemplateId = UserTemplateId,
		ContainerId = "container-1",
		TemplateId = TemplateId,
		TemplateName = "Basic Scan",
		Name = "Mine",
		Description = "My template",
		OwnerId = Guid.Parse("aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee"),
		DefaultPermissions = "no_access",
		UserPermissions = "configure",
		ResultsVisibility = "dashboard",
		Permissions = [Grant()],
		IsShared = true,
		CreatedAt = At(10, 0),
		UpdatedAt = At(11, 0)
	};

	private static void ShouldMatchUserTemplate(WasUserTemplate template)
	{
		template.Should().BeEquivalentTo(ExpectedUserTemplate(), o => WithoutJsonElements(o).Excluding(t => t.Settings));
		template.Settings.ShouldMatchSettingsTestData();
		template.AdditionalProperties!.Value.GetProperty("team").GetString().Should().Be("web");
	}

	[Fact]
	public async Task List_SendsPagingAndReadsTemplates()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.ListAsync(Paging, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/templates", PagingQuery);

		var page = await TestClient.ReadAsync<TenableCloudClient, WasPage<WasTemplate>>(
			(c, ct) => c.WebAppScanning.Templates.ListAsync(null, ct), $$"""{"pagination": {{PaginationJson}}, "items": [{{TemplateJson}}]}""");
		page.Pagination.Should().BeEquivalentTo(ExpectedPagination);
		ShouldMatchTemplate(page.Items.Should().ContainSingle().Subject);
	}

	[Fact]
	public async Task Get_ReadsTemplate()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.GetAsync(TemplateId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, "/was/v2/templates/bbbbbbbb-cccc-4ddd-8eee-ffffffffffff");

		ShouldMatchTemplate(await TestClient.ReadAsync<TenableCloudClient, WasTemplate>((c, ct) => c.WebAppScanning.Templates.GetAsync(TemplateId, ct), TemplateJson));
	}

	[Fact]
	public async Task SearchUserTemplates_PostsFilterAndIsAllowedWhenReadOnly()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.SearchUserTemplatesAsync(Paging, Filter(), ct), "{}");
		call.ShouldBe(HttpMethod.Post, "/was/v2/user-templates/search", PagingQuery, FilterJson);

		var page = await ReadWhenReadOnlyAsync<TenableCloudClient, WasPage<WasUserTemplate>>(
			(c, ct) => c.WebAppScanning.Templates.SearchUserTemplatesAsync(null, new WasFilter(), ct), $$"""{"items": [{{UserTemplateJson}}]}""");
		ShouldMatchUserTemplate(page.Items.Should().ContainSingle().Subject);
	}

	[Fact]
	public async Task GetUserTemplate_ReadsTemplate()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.GetUserTemplateAsync(UserTemplateId, ct), "{}");
		call.ShouldBe(HttpMethod.Get, UserTemplatePath);

		ShouldMatchUserTemplate(await TestClient.ReadAsync<TenableCloudClient, WasUserTemplate>((c, ct) => c.WebAppScanning.Templates.GetUserTemplateAsync(UserTemplateId, ct), UserTemplateJson));
	}

	[Fact]
	public async Task UpdateUserTemplate_PutsEveryField()
	{
		var request = new WasUserTemplateRequest
		{
			Name = "Mine",
			OwnerId = Guid.Parse("aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee"),
			TemplateId = TemplateId,
			Description = "My template",
			DefaultPermissions = "no_access",
			ResultsVisibility = "private",
			Permissions = [Grant()],
			Settings = new WasScanSettings { Timeout = "01:00:00" }
		};
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.UpdateUserTemplateAsync(UserTemplateId, request, ct), "{}");
		call.ShouldBe(
			HttpMethod.Put,
			UserTemplatePath,
			body: $$$"""{"name":"Mine","owner_id":"aaaaaaaa-bbbb-4ccc-8ddd-eeeeeeeeeeee","template_id":"bbbbbbbb-cccc-4ddd-8eee-ffffffffffff","description":"My template","default_permissions":"no_access","results_visibility":"private","permissions":[{{{GrantJson}}}],"settings":{"timeout":"01:00:00"}}""");

		ShouldMatchUserTemplate(await TestClient.ReadAsync<TenableCloudClient, WasUserTemplate>((c, ct) => c.WebAppScanning.Templates.UpdateUserTemplateAsync(UserTemplateId, request, ct), UserTemplateJson));
	}

	[Fact]
	public async Task DeleteUserTemplate_DeletesTemplate()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.DeleteUserTemplateAsync(UserTemplateId, ct), "{}");
		call.ShouldBe(HttpMethod.Delete, UserTemplatePath);
	}

	[Fact]
	public async Task Writes_AreRefusedWhenReadOnly()
	{
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Templates.UpdateUserTemplateAsync(UserTemplateId, new WasUserTemplateRequest { Name = "x", OwnerId = Guid.Empty, TemplateId = TemplateId }, ct),
			"PUT",
			UserTemplatePath);
		await ShouldBeRefusedWhenReadOnlyAsync<TenableCloudClient>((c, ct) => c.WebAppScanning.Templates.DeleteUserTemplateAsync(UserTemplateId, ct), "DELETE", UserTemplatePath);
	}

	[Fact]
	public Task InUse_RaisesApiException()
		=> TestClient.ShouldFailAsync<TenableCloudClient>(
			(c, ct) => c.WebAppScanning.Templates.DeleteUserTemplateAsync(UserTemplateId, ct),
			HttpStatusCode.BadRequest,
			"""{"message": "The template is used by scan configurations"}""",
			"The template is used by scan configurations");

	private static void ShouldMatchTemplate(WasTemplate template)
	{
		template.Should().BeEquivalentTo(
			new WasTemplate
			{
				TemplateId = TemplateId,
				Name = "Basic Scan",
				Description = "A basic scan",
				PluginState = "locked",
				ScannerTypes = ["scanner", "cloud_group"],
				Plugins = [new WasPluginSummary { PluginId = 98000, Name = "SQL Injection", Family = "Injection", Policy = ["api", "basic"] }]
			},
			o => o.Excluding(t => t.Settings));
		template.Settings.ShouldMatchSettingsTestData();
	}
}
