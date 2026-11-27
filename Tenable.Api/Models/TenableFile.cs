namespace Tenable.Api.Models;

/// <summary>A file sent as one part of a <see cref="TenableMultipartRequest"/>.</summary>
/// <param name="FileName">The file name Tenable sees, such as <c>indicators.csv</c>.</param>
/// <param name="Content">The file's bytes. They are kept in memory so the request can be retried.</param>
/// <param name="ContentType">The media type, such as <c>text/csv</c>; <c>application/octet-stream</c> when unknown.</param>
public sealed record TenableFile(string FileName, ReadOnlyMemory<byte> Content, string ContentType)
{
	/// <summary>Creates a file part of type <c>application/octet-stream</c>.</summary>
	/// <param name="fileName">The file name Tenable sees.</param>
	/// <param name="content">The file's bytes.</param>
	public TenableFile(string fileName, ReadOnlyMemory<byte> content) : this(fileName, content, "application/octet-stream")
	{
	}
}
