using System.Text.Json.Serialization;

namespace Tenable.Api.IdentityExposure.Models;

/// <summary>The application settings that can be both read and changed.</summary>
public abstract class ApplicationSettingsBase
{
	/// <summary>Whether users can register an account themselves (<c>userRegistration</c>).</summary>
	[JsonPropertyName("userRegistration")]
	public bool? UserRegistration { get; init; }

	/// <summary>Whether activity logs are recorded (<c>activityLogsIsActive</c>).</summary>
	[JsonPropertyName("activityLogsIsActive")]
	public bool? ActivityLogsIsActive { get; init; }

	/// <summary>How many months activity logs are kept (<c>activityLogsRetentionDurationInMonth</c>).</summary>
	[JsonPropertyName("activityLogsRetentionDurationInMonth")]
	public int? ActivityLogsRetentionDurationInMonth { get; init; }

	/// <summary>Whether to use TLS for the connection to the SMTP server (<c>tls</c>).</summary>
	[JsonPropertyName("tls")]
	public bool? Tls { get; init; }

	/// <summary>The sender address of the email notifications (<c>emailSender</c>).</summary>
	[JsonPropertyName("emailSender")]
	public string? EmailSender { get; init; }

	/// <summary>The ID of the default security profile for new users (<c>defaultProfileId</c>).</summary>
	[JsonPropertyName("defaultProfileId")]
	public int? DefaultProfileId { get; init; }

	/// <summary>The internal certificate (<c>internalCertificate</c>).</summary>
	[JsonPropertyName("internalCertificate")]
	public string? InternalCertificate { get; init; }

	/// <summary>Whether telemetry is enabled (<c>telemetryEnabled</c>).</summary>
	[JsonPropertyName("telemetryEnabled")]
	public bool? TelemetryEnabled { get; init; }

	/// <summary>Whether Indicators of Attack are configured automatically (<c>ioaAutomaticConfiguration</c>).</summary>
	[JsonPropertyName("ioaAutomaticConfiguration")]
	public bool? IoaAutomaticConfiguration { get; init; }

	/// <summary>Whether usage statistics are sent to Tenable Cloud (<c>cloudStatisticsIsActive</c>).</summary>
	[JsonPropertyName("cloudStatisticsIsActive")]
	public bool? CloudStatisticsIsActive { get; init; }

	/// <summary>Whether the global health check status is displayed in the interface (<c>healthCheckGlobalStatusDisplayEnabled</c>).</summary>
	[JsonPropertyName("healthCheckGlobalStatusDisplayEnabled")]
	public bool? HealthCheckGlobalStatusDisplayEnabled { get; init; }

	/// <summary>The address of the SMTP server that sends email notifications (<c>smtpServerAddress</c>).</summary>
	[JsonPropertyName("smtpServerAddress")]
	public string? SmtpServerAddress { get; init; }

	/// <summary>The port of the SMTP server (<c>smtpServerPort</c>).</summary>
	[JsonPropertyName("smtpServerPort")]
	public int? SmtpServerPort { get; init; }

	/// <summary>The account used to authenticate to the SMTP server (<c>smtpAccount</c>).</summary>
	[JsonPropertyName("smtpAccount")]
	public string? SmtpAccount { get; init; }

	/// <summary>The password of the SMTP account (<c>smtpAccountPassword</c>).</summary>
	[JsonPropertyName("smtpAccountPassword")]
	public string? SmtpAccountPassword { get; init; }

	/// <summary>Whether to use STARTTLS for the connection to the SMTP server (<c>smtpUseStartTLS</c>).</summary>
	[JsonPropertyName("smtpUseStartTLS")]
	public bool? SmtpUseStartTls { get; init; }

	/// <summary>The ID of the relay that connects to the SMTP server (<c>smtpRelayId</c>).</summary>
	[JsonPropertyName("smtpRelayId")]
	public int? SmtpRelayId { get; init; }

	/// <summary>The unique identifier (UUID) of the relay that connects to the SMTP server (<c>smtpRelayUuid</c>).</summary>
	[JsonPropertyName("smtpRelayUuid")]
	public string? SmtpRelayUuid { get; init; }

	/// <summary>How to authenticate to the SMTP server: <c>basic</c> for an account and password, or <c>office365</c> for Microsoft 365 OAuth (<c>smtpAuthenticationMethod</c>).</summary>
	[JsonPropertyName("smtpAuthenticationMethod")]
	public string? SmtpAuthenticationMethod { get; init; }

	/// <summary>The Microsoft 365 tenant ID. Applies when <c>smtpAuthenticationMethod</c> is <c>office365</c> (<c>smtpOffice365TenantId</c>).</summary>
	[JsonPropertyName("smtpOffice365TenantId")]
	public string? SmtpOffice365TenantId { get; init; }

	/// <summary>The Microsoft 365 client ID. Applies when <c>smtpAuthenticationMethod</c> is <c>office365</c> (<c>smtpOffice365ClientId</c>).</summary>
	[JsonPropertyName("smtpOffice365ClientId")]
	public string? SmtpOffice365ClientId { get; init; }

	/// <summary>The Microsoft 365 client secret. Applies when <c>smtpAuthenticationMethod</c> is <c>office365</c> (<c>smtpOffice365Secret</c>).</summary>
	[JsonPropertyName("smtpOffice365Secret")]
	public string? SmtpOffice365Secret { get; init; }

	/// <summary>The sender email address for Microsoft 365. Applies when <c>smtpAuthenticationMethod</c> is <c>office365</c> (<c>smtpOffice365SenderEmail</c>).</summary>
	[JsonPropertyName("smtpOffice365SenderEmail")]
	public string? SmtpOffice365SenderEmail { get; init; }

	/// <summary>The sender name for Microsoft 365. Applies when <c>smtpAuthenticationMethod</c> is <c>office365</c> (<c>smtpOffice365SenderName</c>).</summary>
	[JsonPropertyName("smtpOffice365SenderName")]
	public string? SmtpOffice365SenderName { get; init; }
}
