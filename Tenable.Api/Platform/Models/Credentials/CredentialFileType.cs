using System.Text.Json.Serialization;

namespace Tenable.Api.Platform.Models.Credentials;

/// <summary>The kind of file uploaded for a managed credential, which Tenable validates.</summary>
public enum CredentialFileType
{
	/// <summary>A value this library does not know.</summary>
	Unknown = 0,

	/// <summary>A PEM file (<c>pem</c>).</summary>
	[JsonStringEnumMemberName("pem")]
	Pem,

	/// <summary>A JSON file (<c>json</c>).</summary>
	[JsonStringEnumMemberName("json")]
	Json,

	/// <summary>A CSV file in one of the column layouts Tenable documents (<c>csv</c>).</summary>
	[JsonStringEnumMemberName("csv")]
	Csv,

	/// <summary>A PKCS #12 file (<c>p12</c>).</summary>
	[JsonStringEnumMemberName("p12")]
	P12,

	/// <summary>An OpenSSH RSA or DSA key or certificate (<c>ssh</c>).</summary>
	[JsonStringEnumMemberName("ssh")]
	Ssh,

	/// <summary>An X.509 certificate (<c>x.509</c>).</summary>
	[JsonStringEnumMemberName("x.509")]
	X509,

	/// <summary>A Netscape cookies file (<c>cookie</c>).</summary>
	[JsonStringEnumMemberName("cookie")]
	Cookie
}
