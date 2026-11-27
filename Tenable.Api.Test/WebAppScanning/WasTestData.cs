using System.Text.Json;
using AwesomeAssertions.Equivalency;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.Test.WebAppScanning;

/// <summary>Web App Scanning responses and expectations shared by several test classes.</summary>
internal static class WasTestData
{
	public static readonly Guid ScanId = Guid.Parse("d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e");

	public static readonly Guid ConfigId = Guid.Parse("8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e");

	public const string PaginationJson = """{"total": 1, "limit": 10, "offset": 0, "sort": [{"name": "created_at", "order": "desc"}]}""";

	public static readonly WasPagination ExpectedPagination = new() { Total = 1, Limit = 10, Offset = 0, Sort = [new WasSort { Name = "created_at", Order = "desc" }] };

	public const string FilterJson = """{"AND":[{"field":"status","operator":"eq","value":"completed"},{"field":"target","operator":"match","value":"example"}]}""";

	public static WasFilter Filter() => new()
	{
		And = [new WasFilter { Field = "status", Operator = "eq", Value = "completed" }, new WasFilter { Field = "target", Operator = "match", Value = "example" }]
	};

	public static readonly WasPageOptions Paging = new() { Limit = 50, Offset = 100, Sort = "created_at:desc" };

	public const string PagingQuery = "?limit=50&offset=100&sort=created_at%3Adesc";

	public const string ScanJson = """
		{"scan_id": "d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e", "parent_id": "11111111-2222-4333-8444-555555555555",
		"asset_id": "22222222-3333-4444-8555-666666666666", "user_id": "33333333-4444-4555-8666-777777777777",
		"config_id": "8e1b7a5a-1d0b-4c39-9d6e-2b3f4a5c6d7e", "target": "https://www.example.com", "template_name": "Basic Scan",
		"requested_action": "start", "status": "completed", "created_at": "2026-11-01T10:00:00Z", "updated_at": "2026-11-01T11:00:00Z",
		"started_at": "2026-11-01T10:01:00Z", "finalized_at": "2026-11-01T10:59:00Z", "scanner": {"group_name": "US Cloud Scanners"}, "notes": [{"title": "n"}],
		"metadata": {"queued_urls": 1, "crawled_urls": 2, "found_urls": 3, "audited_urls": 4, "queued_pages": 5, "audited_pages": 6, "request_count": 7,
			"response_time": 8, "finalized_children": 9, "total_children": 10, "scan_status": "completed"}}
		""";

	public static WasScan ExpectedScan() => new()
	{
		ScanId = ScanId,
		ParentId = Guid.Parse("11111111-2222-4333-8444-555555555555"),
		AssetId = Guid.Parse("22222222-3333-4444-8555-666666666666"),
		UserId = Guid.Parse("33333333-4444-4555-8666-777777777777"),
		ConfigId = ConfigId,
		Target = "https://www.example.com",
		TemplateName = "Basic Scan",
		RequestedAction = "start",
		Status = "completed",
		CreatedAt = At(10, 0),
		UpdatedAt = At(11, 0),
		StartedAt = At(10, 1),
		FinalizedAt = At(10, 59),
		Scanner = new WasScanner { GroupName = "US Cloud Scanners" },
		Metadata = new WasScanMetadata
		{
			QueuedUrls = 1,
			CrawledUrls = 2,
			FoundUrls = 3,
			AuditedUrls = 4,
			QueuedPages = 5,
			AuditedPages = 6,
			RequestCount = 7,
			ResponseTime = 8,
			FinalizedChildren = 9,
			TotalChildren = 10,
			ScanStatus = "completed"
		}
	};

	public const string VulnerabilityJson = """
		{"vuln_id": "44444444-5555-4666-8777-888888888888", "scan_id": "d1a6fca4-9e8a-4e3b-8c2b-1f2a3b4c5d6e", "plugin_id": 98000,
		"uri": "https://www.example.com/login", "is_page": false, "created_at": "2026-11-01T10:30:00Z",
		"details": {"input_name": "user", "input_type": "form", "output": "Injected", "proof": "root:x:0:0", "payload": "cmd", "selector": "//form",
			"selector_url": "https://www.example.com/foo", "signature": "root:.*",
			"request": {"headers": "POST /foo HTTP/1.1", "body": "user=cmd"}, "response": {"headers": "HTTP/1.1 200 OK", "body": "root:x:0:0", "time": 0.25}},
		"attachments": [{"attachment_id": "55555555-6666-4777-8888-999999999999", "attachment_name": "proof.txt", "file_type": "text/plain",
			"md5": "d41d8cd98f00b204e9800998ecf8427e", "size": 512, "created_at": "2026-11-01T10:31:00Z"}]}
		""";

	public static WasVulnerability ExpectedVulnerability() => new()
	{
		VulnId = Guid.Parse("44444444-5555-4666-8777-888888888888"),
		ScanId = ScanId,
		PluginId = 98000,
		Uri = "https://www.example.com/login",
		IsPage = false,
		CreatedAt = At(10, 30),
		Details = new WasVulnerabilityDetails
		{
			InputName = "user",
			InputType = "form",
			Output = "Injected",
			Proof = "root:x:0:0",
			Payload = "cmd",
			Selector = "//form",
			SelectorUrl = "https://www.example.com/foo",
			Signature = "root:.*",
			Request = new WasHttpMessage { Headers = "POST /foo HTTP/1.1", Body = "user=cmd" },
			Response = new WasHttpMessage { Headers = "HTTP/1.1 200 OK", Body = "root:x:0:0", Time = 0.25 }
		},
		Attachments =
		[
			new WasAttachment
			{
				AttachmentId = Guid.Parse("55555555-6666-4777-8888-999999999999"),
				AttachmentName = "proof.txt",
				FileType = "text/plain",
				Md5 = "d41d8cd98f00b204e9800998ecf8427e",
				Size = 512,
				CreatedAt = At(10, 31)
			}
		]
	};

	public static DateTimeOffset At(int hour, int minute) => new(2026, 11, 1, hour, minute, 0, TimeSpan.Zero);

	public static EquivalencyOptions<T> WithoutJsonElements<T>(EquivalencyOptions<T> options)
		=> options.Excluding(m => m.Type == typeof(JsonElement?) || m.Type == typeof(IReadOnlyList<JsonElement>));
}
