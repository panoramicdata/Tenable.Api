using System.Net.Http.Headers;

namespace Tenable.Api.WebAppScanning.Models;

/// <summary>
/// The format of a Web App Scanning scan report. Tenable reads it from the request's <c>Content-Type</c> header, even on
/// the <c>GET</c> that downloads the report, so it is sent as an empty body of that media type.
/// </summary>
/// <remarks>Each property returns a new instance; pass it to one request.</remarks>
public sealed class WasReportFormat : ByteArrayContent
{
	private WasReportFormat(string mediaType) : base([])
		=> Headers.ContentType = new MediaTypeHeaderValue(mediaType);

	/// <summary>JSON (<c>application/json</c>).</summary>
	public static WasReportFormat Json => new("application/json");

	/// <summary>PDF (<c>application/pdf</c>).</summary>
	public static WasReportFormat Pdf => new("application/pdf");

	/// <summary>CSV (<c>text/csv</c>).</summary>
	public static WasReportFormat Csv => new("text/csv");

	/// <summary>HTML (<c>text/html</c>).</summary>
	public static WasReportFormat Html => new("text/html");

	/// <summary>XML (<c>text/xml</c>).</summary>
	public static WasReportFormat Xml => new("text/xml");
}
