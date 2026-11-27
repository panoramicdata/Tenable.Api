using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.IntegrationTest.WebAppScanning;

[Collection(TenableTestGroup.Name)]
public class WebAppScanningReadTests(TenableFixture fixture)
{
	private static readonly WasPageOptions FirstFive = new() { Limit = 5 };

	[Fact]
	public async Task ConfigurationsScansAndTheirVulnerabilities_AreSearchedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var was = fixture.Cloud.WebAppScanning;
		var configs = await was.Configurations.SearchAsync(FirstFive, new WasFilter(), ct);
		configs.Items.Should().HaveCountLessThanOrEqualTo(5);
		(await was.Filters.ListConfigFiltersAsync(ct)).Filters.Should().NotBeEmpty();

		if (configs.Items is [{ ConfigId: { } configId }, ..])
		{
			(await was.Configurations.GetAsync(configId, ct)).ConfigId.Should().Be(configId);
			(await was.Filters.ListScanFiltersAsync(configId, ct)).Filters.Should().NotBeNull();
			var scans = await was.Scans.SearchAsync(configId, FirstFive, new WasFilter(), ct);

			if (scans.Items is [{ ScanId: { } scanId }, ..])
			{
				(await was.Scans.GetAsync(scanId, ct)).ScanId.Should().Be(scanId);
				(await was.Scans.ListNotesAsync(scanId, FirstFive, ct)).Items.Should().HaveCountLessThanOrEqualTo(5);
				(await was.Scans.SearchVulnerabilitiesAsync(scanId, FirstFive, new WasFilter(), ct)).Items.Should().HaveCountLessThanOrEqualTo(5);
				(await was.Filters.ListScanVulnerabilityFiltersAsync(scanId, ct)).Filters.Should().NotBeNull();
			}
		}
	}

	[Fact]
	public async Task Vulnerabilities_AreSearchedAndRead()
	{
		var ct = TestContext.Current.CancellationToken;
		var was = fixture.Cloud.WebAppScanning;
		var page = await was.Vulnerabilities.SearchAsync(FirstFive, new WasFilter(), ct);
		(await was.Filters.ListVulnerabilityFiltersAsync(ct)).Filters.Should().NotBeEmpty();

		if (page.Items is [{ VulnId: { } vulnId }, ..])
		{
			var vulnerability = await was.Vulnerabilities.GetAsync(vulnId, ct);
			vulnerability.VulnId.Should().Be(vulnId);

			if (vulnerability.Attachments is [{ AttachmentId: { } attachmentId }, ..])
			{
				using var attachment = await was.Vulnerabilities.DownloadAttachmentAsync(attachmentId, ct);
				(await attachment.ReadAsByteArrayAsync(ct)).Should().NotBeNull();
			}
		}
	}

	[Fact]
	public async Task TemplatesPluginsFoldersAndExports_AreListed()
	{
		var ct = TestContext.Current.CancellationToken;
		var was = fixture.Cloud.WebAppScanning;

		var templates = await was.Templates.ListAsync(FirstFive, ct);
		if (templates.Items is [{ TemplateId: { } templateId }, ..])
		{
			(await was.Templates.GetAsync(templateId, ct)).TemplateId.Should().Be(templateId);
		}

		var userTemplates = await was.Templates.SearchUserTemplatesAsync(FirstFive, new WasFilter(), ct);
		(await was.Filters.ListUserTemplateFiltersAsync(ct)).Filters.Should().NotBeNull();
		if (userTemplates.Items is [{ UserTemplateId: { } userTemplateId }, ..])
		{
			(await was.Templates.GetUserTemplateAsync(userTemplateId, ct)).UserTemplateId.Should().Be(userTemplateId);
		}

		var plugins = await was.Plugins.ListAsync(FirstFive, ct);
		if (plugins.Items is [{ PluginId: { } pluginId }, ..])
		{
			(await was.Plugins.GetAsync(pluginId, ct)).PluginId.Should().Be(pluginId);
		}

		(await was.Folders.ListAsync(ct)).Should().OnlyContain(f => f.FolderId != null);
		var exports = await was.Exports.ListAsync(ct);
		if (exports.Exports is [{ Uuid: { } exportUuid }, ..])
		{
			(await was.Exports.GetStatusAsync(exportUuid, ct)).Uuid.Should().Be(exportUuid);
		}
	}
}
