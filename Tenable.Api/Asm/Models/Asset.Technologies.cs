using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <content>Web technologies detected on the asset (<c>wtech.*</c>).</content>
public sealed partial class Asset
{
	/// <summary>CMSs used by the Asset (<c>wtech.Content Management Systems</c>).</summary>
	[JsonPropertyName("wtech.Content Management Systems")]
	public IReadOnlyList<string> TechContentManagementSystems { get; init; } = [];

	/// <summary>Message boards used by the Asset (<c>wtech.Message Boards</c>).</summary>
	[JsonPropertyName("wtech.Message Boards")]
	public IReadOnlyList<string> TechMessageBoards { get; init; } = [];

	/// <summary>Database managers used by the Asset (<c>wtech.Database Managers</c>).</summary>
	[JsonPropertyName("wtech.Database Managers")]
	public IReadOnlyList<string> TechDatabaseManagers { get; init; } = [];

	/// <summary>Documentation tools used by the Asset (<c>wtech.Documentation Tools</c>).</summary>
	[JsonPropertyName("wtech.Documentation Tools")]
	public IReadOnlyList<string> TechDocumentationTools { get; init; } = [];

	/// <summary>Javascript widgets used by the Asset (<c>wtech.Widgets</c>).</summary>
	[JsonPropertyName("wtech.Widgets")]
	public IReadOnlyList<string> TechWidgets { get; init; } = [];

	/// <summary>Ecommerce solutions used by the Asset (<c>wtech.Ecommerce</c>).</summary>
	[JsonPropertyName("wtech.Ecommerce")]
	public IReadOnlyList<string> TechEcommerce { get; init; } = [];

	/// <summary>Photo galleries used by the Asset (<c>wtech.Photo Galleries</c>).</summary>
	[JsonPropertyName("wtech.Photo Galleries")]
	public IReadOnlyList<string> TechPhotoGalleries { get; init; } = [];

	/// <summary>Wiki software used by the Asset (<c>wtech.Wikis</c>).</summary>
	[JsonPropertyName("wtech.Wikis")]
	public IReadOnlyList<string> TechWikis { get; init; } = [];

	/// <summary>Hosting panels used by the Asset (<c>wtech.Hosting Panels</c>).</summary>
	[JsonPropertyName("wtech.Hosting Panels")]
	public IReadOnlyList<string> TechHostingPanels { get; init; } = [];

	/// <summary>Analytics software used by the Asset (<c>wtech.Analytics</c>).</summary>
	[JsonPropertyName("wtech.Analytics")]
	public IReadOnlyList<string> TechAnalytics { get; init; } = [];

	/// <summary>Blogging software used by the Asset (<c>wtech.Blogs</c>).</summary>
	[JsonPropertyName("wtech.Blogs")]
	public IReadOnlyList<string> TechBlogs { get; init; } = [];

	/// <summary>JavaScript frameworks used by the Asset (<c>wtech.JavaScript Frameworks</c>).</summary>
	[JsonPropertyName("wtech.JavaScript Frameworks")]
	public IReadOnlyList<string> TechJavaScriptFrameworks { get; init; } = [];

	/// <summary>Issue trackers used by the Asset (<c>wtech.Issue Trackers</c>).</summary>
	[JsonPropertyName("wtech.Issue Trackers")]
	public IReadOnlyList<string> TechIssueTrackers { get; init; } = [];

	/// <summary>Video players used by the Asset (<c>wtech.Video Players</c>).</summary>
	[JsonPropertyName("wtech.Video Players")]
	public IReadOnlyList<string> TechVideoPlayers { get; init; } = [];

	/// <summary>Comment systems used by the Asset (<c>wtech.Comment Systems</c>).</summary>
	[JsonPropertyName("wtech.Comment Systems")]
	public IReadOnlyList<string> TechCommentSystems { get; init; } = [];

	/// <summary>CAPTCHA software used by the Asset (<c>wtech.CAPTCHAs</c>).</summary>
	[JsonPropertyName("wtech.CAPTCHAs")]
	public IReadOnlyList<string> TechCaptchas { get; init; } = [];

	/// <summary>Font scripts used by the Asset (<c>wtech.Font Scripts</c>).</summary>
	[JsonPropertyName("wtech.Font Scripts")]
	public IReadOnlyList<string> TechFontScripts { get; init; } = [];

	/// <summary>Web frameworks used by the Asset (<c>wtech.Web Frameworks</c>).</summary>
	[JsonPropertyName("wtech.Web Frameworks")]
	public IReadOnlyList<string> TechWebFrameworks { get; init; } = [];

	/// <summary>Misc software used by the Asset (<c>wtech.Miscellaneous</c>).</summary>
	[JsonPropertyName("wtech.Miscellaneous")]
	public IReadOnlyList<string> TechMiscellaneous { get; init; } = [];

	/// <summary>Editor software used by the Asset (<c>wtech.Editors</c>).</summary>
	[JsonPropertyName("wtech.Editors")]
	public IReadOnlyList<string> TechEditors { get; init; } = [];

	/// <summary>Learning management systems used by the Asset (<c>wtech.Learning Management Systems</c>).</summary>
	[JsonPropertyName("wtech.Learning Management Systems")]
	public IReadOnlyList<string> TechLearningManagementSystems { get; init; } = [];

	/// <summary>Web servers running on the Asset (<c>wtech.Web Servers</c>).</summary>
	[JsonPropertyName("wtech.Web Servers")]
	public IReadOnlyList<string> TechWebServers { get; init; } = [];

	/// <summary>Web application firewalls used by the Asset (<c>wtech.Web Application Firewall</c>).</summary>
	[JsonPropertyName("wtech.Web Application Firewall")]
	public IReadOnlyList<string> TechWebApplicationFirewall { get; init; } = [];

	/// <summary>Cache tools used by the Asset (<c>wtech.Cache Tools</c>).</summary>
	[JsonPropertyName("wtech.Cache Tools")]
	public IReadOnlyList<string> TechCacheTools { get; init; } = [];

	/// <summary>Rich text editors used by the Asset (<c>wtech.Rich Text Editors</c>).</summary>
	[JsonPropertyName("wtech.Rich Text Editors")]
	public IReadOnlyList<string> TechRichTextEditors { get; init; } = [];

	/// <summary>JavaScript graphics used by the Asset (<c>wtech.JavaScript Graphics</c>).</summary>
	[JsonPropertyName("wtech.JavaScript Graphics")]
	public IReadOnlyList<string> TechJavaScriptGraphics { get; init; } = [];

	/// <summary>Mobile frameworks used by the Asset (<c>wtech.Mobile Frameworks</c>).</summary>
	[JsonPropertyName("wtech.Mobile Frameworks")]
	public IReadOnlyList<string> TechMobileFrameworks { get; init; } = [];

	/// <summary>Programming languages used by the Asset (<c>wtech.Programming Languages</c>).</summary>
	[JsonPropertyName("wtech.Programming Languages")]
	public IReadOnlyList<string> TechProgrammingLanguages { get; init; } = [];

	/// <summary>Operating systems used by the Asset (<c>wtech.Operating Systems</c>).</summary>
	[JsonPropertyName("wtech.Operating Systems")]
	public IReadOnlyList<string> TechOperatingSystems { get; init; } = [];

	/// <summary>Search engines used by the Asset (<c>wtech.Search Engines</c>).</summary>
	[JsonPropertyName("wtech.Search Engines")]
	public IReadOnlyList<string> TechSearchEngines { get; init; } = [];

	/// <summary>Web mail used by the Asset (<c>wtech.Web Mail</c>).</summary>
	[JsonPropertyName("wtech.Web Mail")]
	public IReadOnlyList<string> TechWebMail { get; init; } = [];

	/// <summary>CDNs used by the Asset (<c>wtech.Content Delivery Networks</c>).</summary>
	[JsonPropertyName("wtech.Content Delivery Networks")]
	public IReadOnlyList<string> TechContentDeliveryNetworks { get; init; } = [];

	/// <summary>Marketing automation software used by the Asset (<c>wtech.Marketing Automation</c>).</summary>
	[JsonPropertyName("wtech.Marketing Automation")]
	public IReadOnlyList<string> TechMarketingAutomation { get; init; } = [];

	/// <summary>Web server extensions used by the Asset (<c>wtech.Web Server Extensions</c>).</summary>
	[JsonPropertyName("wtech.Web Server Extensions")]
	public IReadOnlyList<string> TechWebServerExtensions { get; init; } = [];

	/// <summary>Databases used by the Asset (<c>wtech.Databases</c>).</summary>
	[JsonPropertyName("wtech.Databases")]
	public IReadOnlyList<string> TechDatabases { get; init; } = [];

	/// <summary>Maps software used by the Asset (<c>wtech.Maps</c>).</summary>
	[JsonPropertyName("wtech.Maps")]
	public IReadOnlyList<string> TechMaps { get; init; } = [];

	/// <summary>Advertising networks used by the Asset (<c>wtech.Advertising Networks</c>).</summary>
	[JsonPropertyName("wtech.Advertising Networks")]
	public IReadOnlyList<string> TechAdvertisingNetworks { get; init; } = [];

	/// <summary>Network devices used by the Asset (<c>wtech.Network Devices</c>).</summary>
	[JsonPropertyName("wtech.Network Devices")]
	public IReadOnlyList<string> TechNetworkDevices { get; init; } = [];

	/// <summary>Media servers used by the Asset (<c>wtech.Media Servers</c>).</summary>
	[JsonPropertyName("wtech.Media Servers")]
	public IReadOnlyList<string> TechMediaServers { get; init; } = [];

	/// <summary>Webcam software used by the Asset (<c>wtech.Webcams</c>).</summary>
	[JsonPropertyName("wtech.Webcams")]
	public IReadOnlyList<string> TechWebcams { get; init; } = [];

	/// <summary>Printer libraries used by the Asset (<c>wtech.Printers</c>).</summary>
	[JsonPropertyName("wtech.Printers")]
	public IReadOnlyList<string> TechPrinters { get; init; } = [];

	/// <summary>Payment processors used by the Asset (<c>wtech.Payment Processors</c>).</summary>
	[JsonPropertyName("wtech.Payment Processors")]
	public IReadOnlyList<string> TechPaymentProcessors { get; init; } = [];

	/// <summary>Paywalls used by the Asset (<c>wtech.Paywalls</c>).</summary>
	[JsonPropertyName("wtech.Paywalls")]
	public IReadOnlyList<string> TechPaywalls { get; init; } = [];

	/// <summary>Tag managers used by the Asset (<c>wtech.Tag Managers</c>).</summary>
	[JsonPropertyName("wtech.Tag Managers")]
	public IReadOnlyList<string> TechTagManagers { get; init; } = [];

	/// <summary>Build CI systems used by the Asset (<c>wtech.Build/Continuous Integration Systems</c>).</summary>
	[JsonPropertyName("wtech.Build/Continuous Integration Systems")]
	public IReadOnlyList<string> TechBuildCiSystems { get; init; } = [];

	/// <summary>Control systems used by the Asset (<c>wtech.Control Systems</c>).</summary>
	[JsonPropertyName("wtech.Control Systems")]
	public IReadOnlyList<string> TechControlSystems { get; init; } = [];

	/// <summary>Remote access software used by the Asset (<c>wtech.Remote Access</c>).</summary>
	[JsonPropertyName("wtech.Remote Access")]
	public IReadOnlyList<string> TechRemoteAccess { get; init; } = [];

	/// <summary>Reverse proxies used by the Asset (<c>wtech.Reverse Proxy</c>).</summary>
	[JsonPropertyName("wtech.Reverse Proxy")]
	public IReadOnlyList<string> TechReverseProxy { get; init; } = [];

	/// <summary>Development tools used by the Asset (<c>wtech.Development Tools</c>).</summary>
	[JsonPropertyName("wtech.Development Tools")]
	public IReadOnlyList<string> TechDevelopmentTools { get; init; } = [];

	/// <summary>Network storage software used by the Asset (<c>wtech.Network Storage</c>).</summary>
	[JsonPropertyName("wtech.Network Storage")]
	public IReadOnlyList<string> TechNetworkStorage { get; init; } = [];

	/// <summary>Feed readers used by the Asset (<c>wtech.Feed Readers</c>).</summary>
	[JsonPropertyName("wtech.Feed Readers")]
	public IReadOnlyList<string> TechFeedReaders { get; init; } = [];

	/// <summary>News readers used by the Asset (<c>wtech.News Readers</c>).</summary>
	[JsonPropertyName("wtech.News Readers")]
	public IReadOnlyList<string> TechNewsReaders { get; init; } = [];

	/// <summary>Document management systems used by the Asset (<c>wtech.Document Management Systems</c>).</summary>
	[JsonPropertyName("wtech.Document Management Systems")]
	public IReadOnlyList<string> TechDocumentManagementSystems { get; init; } = [];

	/// <summary>Landing page builders used by the Asset (<c>wtech.Landing Page Builders</c>).</summary>
	[JsonPropertyName("wtech.Landing Page Builders")]
	public IReadOnlyList<string> TechLandingPageBuilders { get; init; } = [];
}
