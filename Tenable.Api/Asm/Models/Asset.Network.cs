using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <content>Geolocation, open ports, blocklists and TLS (<c>ipgeo.*</c>, <c>ports.*</c>, <c>rbls.*</c>, <c>ssl.*</c>).</content>
public sealed partial class Asset
{
	/// <summary>The Autonomous System Organization of the Asset (<c>ipgeo.asn</c>).</summary>
	[JsonPropertyName("ipgeo.asn")]
	public string? GeoAsnOrganization { get; init; }

	/// <summary>Postal code of the Asset (<c>ipgeo.postal</c>).</summary>
	[JsonPropertyName("ipgeo.postal")]
	public string? GeoPostal { get; init; }

	/// <summary>The Autonomous System Number of the Asset (<c>ipgeo.asn_number</c>).</summary>
	[JsonPropertyName("ipgeo.asn_number")]
	public long? GeoAsnNumber { get; init; }

	/// <summary>The city of the asset (<c>ipgeo.city</c>).</summary>
	[JsonPropertyName("ipgeo.city")]
	public string? GeoCity { get; init; }

	/// <summary>Cloud provider of the Asset (<c>ipgeo.cloud</c>).</summary>
	[JsonPropertyName("ipgeo.cloud")]
	public string? GeoCloud { get; init; }

	/// <summary>Whether the Asset is cloud-hosted or not (<c>ipgeo.cloudhosted</c>).</summary>
	[JsonPropertyName("ipgeo.cloudhosted")]
	public bool? GeoIsCloudHosted { get; init; }

	/// <summary>The continent of the asset (<c>ipgeo.continent</c>).</summary>
	[JsonPropertyName("ipgeo.continent")]
	public string? GeoContinent { get; init; }

	/// <summary>The country or region of the asset (<c>ipgeo.country</c>).</summary>
	[JsonPropertyName("ipgeo.country")]
	public string? GeoCountry { get; init; }

	/// <summary>Whether the Asset is located in the EU or not (<c>ipgeo.insideeu</c>).</summary>
	[JsonPropertyName("ipgeo.insideeu")]
	public bool? GeoIsInsideEu { get; init; }

	/// <summary>The latitude of the asset (<c>ipgeo.latitude</c>).</summary>
	[JsonPropertyName("ipgeo.latitude")]
	public double? GeoLatitude { get; init; }

	/// <summary>The longitude of the asset (<c>ipgeo.longitude</c>).</summary>
	[JsonPropertyName("ipgeo.longitude")]
	public double? GeoLongitude { get; init; }

	/// <summary>Country / region where the Asset was registered (<c>ipgeo.registered_country</c>).</summary>
	[JsonPropertyName("ipgeo.registered_country")]
	public string? GeoRegisteredCountry { get; init; }

	/// <summary>The subdivisions (such as states) of the asset (<c>ipgeo.subdivisions</c>).</summary>
	[JsonPropertyName("ipgeo.subdivisions")]
	public IReadOnlyList<string> GeoSubdivisions { get; init; } = [];

	/// <summary>The time zone of the asset (<c>ipgeo.time_zone</c>).</summary>
	[JsonPropertyName("ipgeo.time_zone")]
	public string? GeoTimeZone { get; init; }

	/// <summary>Banners returned by services running on the Asset (<c>ports.banners</c>).</summary>
	[JsonPropertyName("ports.banners")]
	public IReadOnlyList<string> PortBanners { get; init; } = [];

	/// <summary>Ports open on the Asset (<c>ports.ports</c>).</summary>
	[JsonPropertyName("ports.ports")]
	public IReadOnlyList<int> Ports { get; init; } = [];

	/// <summary>Ports that are open AND have non-empty banners (<c>ports.verified_ports</c>).</summary>
	[JsonPropertyName("ports.verified_ports")]
	public IReadOnlyList<int> VerifiedPorts { get; init; } = [];

	/// <summary>Date of last scan for each individual port open on the Asset (<c>ports.lastseen</c>).</summary>
	[JsonPropertyName("ports.lastseen")]
	public IReadOnlyList<DateTimeOffset> PortsLastSeen { get; init; } = [];

	/// <summary>Service running on the Asset (<c>ports.services</c>).</summary>
	[JsonPropertyName("ports.services")]
	public IReadOnlyList<string> PortServices { get; init; } = [];

	/// <summary>Services running on the Asset in CPE format (<c>ports.cpes</c>).</summary>
	[JsonPropertyName("ports.cpes")]
	public IReadOnlyList<string> PortCpes { get; init; } = [];

	/// <summary>IDs of CVEs that apply to the Asset (<c>ports.cves</c>).</summary>
	[JsonPropertyName("ports.cves")]
	public IReadOnlyList<string> Cves { get; init; } = [];

	/// <summary>Unique CVSS3 scores that apply to the Asset (<c>ports.cvss3_scores</c>).</summary>
	[JsonPropertyName("ports.cvss3_scores")]
	public IReadOnlyList<double> Cvss3Scores { get; init; } = [];

	/// <summary>Unique CVSS3 vector strings that apply to the Asset (<c>ports.cvss3_vectors</c>).</summary>
	[JsonPropertyName("ports.cvss3_vectors")]
	public IReadOnlyList<string> Cvss3Vectors { get; init; } = [];

	/// <summary>Realtime Blackhole Lists that contain the Asset (<c>rbls.rbls</c>).</summary>
	[JsonPropertyName("rbls.rbls")]
	public IReadOnlyList<string> Rbls { get; init; } = [];

	/// <summary>Last check of each RBL the Asset appears on (<c>rbls.sampledate</c>).</summary>
	[JsonPropertyName("rbls.sampledate")]
	public IReadOnlyList<DateOnly> RblsSampleDates { get; init; } = [];

	/// <summary>Cypher suites available on the Asset (<c>ssl.available_suites</c>).</summary>
	[JsonPropertyName("ssl.available_suites")]
	public IReadOnlyList<string> SslAvailableSuites { get; init; } = [];

	/// <summary>Peer certificate RSA bit size (<c>ssl.bits</c>).</summary>
	[JsonPropertyName("ssl.bits")]
	public int? SslBits { get; init; }

	/// <summary>True, if the SSL / TLS certificate of the Asset is an EV cert (<c>ssl.ev_cert</c>).</summary>
	[JsonPropertyName("ssl.ev_cert")]
	public bool? SslIsEvCertificate { get; init; }

	/// <summary>SSL fingerprint of the Asset (<c>ssl.fingerprint</c>).</summary>
	[JsonPropertyName("ssl.fingerprint")]
	public string? SslFingerprint { get; init; }

	/// <summary>SSL certificate issuer country / region (<c>ssl.issuer_C</c>).</summary>
	[JsonPropertyName("ssl.issuer_C")]
	public string? SslIssuerCountry { get; init; }

	/// <summary>SSL certificate issuer common name (<c>ssl.issuer_CN</c>).</summary>
	[JsonPropertyName("ssl.issuer_CN")]
	public string? SslIssuerCommonName { get; init; }

	/// <summary>SSL certificate issuer organization (<c>ssl.issuer_O</c>).</summary>
	[JsonPropertyName("ssl.issuer_O")]
	public string? SslIssuerOrganization { get; init; }

	/// <summary>JARM hash of the SSL / TLS data of the Asset. Use this property to group assets by similar SSL / TLS configuration (<c>ssl.jarm</c>).</summary>
	[JsonPropertyName("ssl.jarm")]
	public string? SslJarm { get; init; }

	/// <summary>SSL protocols used by the Asset (<c>ssl.protocol</c>).</summary>
	[JsonPropertyName("ssl.protocol")]
	public IReadOnlyList<string> SslProtocols { get; init; } = [];

	/// <summary>SSL subject alt names of the Asset (<c>ssl.subjectaltname</c>).</summary>
	[JsonPropertyName("ssl.subjectaltname")]
	public IReadOnlyList<string> SslSubjectAltNames { get; init; } = [];

	/// <summary>Date from which the SSL certificate of the Asset is valid (<c>ssl.valid_from</c>).</summary>
	[JsonPropertyName("ssl.valid_from")]
	public DateTimeOffset? SslValidFrom { get; init; }

	/// <summary>Date until the SSL certificate of the Asset is valid (<c>ssl.valid_to</c>).</summary>
	[JsonPropertyName("ssl.valid_to")]
	public DateTimeOffset? SslValidTo { get; init; }

	/// <summary>SSL errors produced by the Asset (<c>ssl.sslerror</c>).</summary>
	[JsonPropertyName("ssl.sslerror")]
	public string? SslError { get; init; }

	/// <summary>SSL serial number of the Asset (<c>ssl.serial_number</c>).</summary>
	[JsonPropertyName("ssl.serial_number")]
	public string? SslSerialNumber { get; init; }
}
