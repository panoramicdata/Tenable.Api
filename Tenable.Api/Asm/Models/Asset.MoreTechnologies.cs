using System.Text.Json.Serialization;

namespace Tenable.Api.Asm.Models;

/// <content>Web technologies detected on the asset, continued (<c>wtech.*</c>).</content>
public sealed partial class Asset
{
	/// <summary>Live chat software used by the Asset (<c>wtech.Live Chat</c>).</summary>
	[JsonPropertyName("wtech.Live Chat")]
	public IReadOnlyList<string> TechLiveChat { get; init; } = [];

	/// <summary>Social profiles used by the Asset (<c>wtech.socialurls</c>).</summary>
	[JsonPropertyName("wtech.socialurls")]
	public IReadOnlyList<string> TechSocialUrls { get; init; } = [];

	/// <summary>Google analytics keys used by the Asset (<c>wtech.gakeys</c>).</summary>
	[JsonPropertyName("wtech.gakeys")]
	public IReadOnlyList<string> TechGoogleAnalyticsKeys { get; init; } = [];

	/// <summary>Google adsense keys used by the Asset (<c>wtech.adsensekeys</c>).</summary>
	[JsonPropertyName("wtech.adsensekeys")]
	public IReadOnlyList<string> TechAdSenseKeys { get; init; } = [];

	/// <summary>Mixed content returned by the Asset (<c>wtech.mixedcontent</c>).</summary>
	[JsonPropertyName("wtech.mixedcontent")]
	public IReadOnlyList<string> TechMixedContent { get; init; } = [];

	/// <summary>Customer relationship management systems used by the Asset (<c>wtech.Customer Relationship Management Systems</c>).</summary>
	[JsonPropertyName("wtech.Customer Relationship Management Systems")]
	public IReadOnlyList<string> TechCustomerRelationshipManagementSystems { get; init; } = [];

	/// <summary>Search engine optimization software used by the Asset (<c>wtech.Search Engine Optimization</c>).</summary>
	[JsonPropertyName("wtech.Search Engine Optimization")]
	public IReadOnlyList<string> TechSearchEngineOptimization { get; init; } = [];

	/// <summary>Accounting systems used by the Asset (<c>wtech.Accounting Systems</c>).</summary>
	[JsonPropertyName("wtech.Accounting Systems")]
	public IReadOnlyList<string> TechAccountingSystems { get; init; } = [];

	/// <summary>Cryptomining software used by the Asset (<c>wtech.Cryptomining</c>).</summary>
	[JsonPropertyName("wtech.Cryptomining")]
	public IReadOnlyList<string> TechCryptomining { get; init; } = [];

	/// <summary>Static site generators used by the Asset (<c>wtech.Static Site Generators</c>).</summary>
	[JsonPropertyName("wtech.Static Site Generators")]
	public IReadOnlyList<string> TechStaticSiteGenerators { get; init; } = [];

	/// <summary>User onboarding software used by the Asset (<c>wtech.User Onboarding</c>).</summary>
	[JsonPropertyName("wtech.User Onboarding")]
	public IReadOnlyList<string> TechUserOnboarding { get; init; } = [];

	/// <summary>JavaScript libraries used by the Asset (<c>wtech.JavaScript Libraries</c>).</summary>
	[JsonPropertyName("wtech.JavaScript Libraries")]
	public IReadOnlyList<string> TechJavaScriptLibraries { get; init; } = [];

	/// <summary>Container software used by the Asset (<c>wtech.Containers</c>).</summary>
	[JsonPropertyName("wtech.Containers")]
	public IReadOnlyList<string> TechContainers { get; init; } = [];

	/// <summary>SaaS solutions used by the Asset (<c>wtech.SaaS</c>).</summary>
	[JsonPropertyName("wtech.SaaS")]
	public IReadOnlyList<string> TechSaas { get; init; } = [];

	/// <summary>PaaS solutions used by the Asset (<c>wtech.PaaS</c>).</summary>
	[JsonPropertyName("wtech.PaaS")]
	public IReadOnlyList<string> TechPaas { get; init; } = [];

	/// <summary>IaaS solutions used by the Asset (<c>wtech.IaaS</c>).</summary>
	[JsonPropertyName("wtech.IaaS")]
	public IReadOnlyList<string> TechIaas { get; init; } = [];

	/// <summary>Load Balancers used by the Asset (<c>wtech.Load Balancer</c>).</summary>
	[JsonPropertyName("wtech.Load Balancer")]
	public IReadOnlyList<string> TechLoadBalancer { get; init; } = [];

	/// <summary>Cookie compliances used by the Asset (<c>wtech.Cookie compliance</c>).</summary>
	[JsonPropertyName("wtech.Cookie compliance")]
	public IReadOnlyList<string> TechCookieCompliance { get; init; } = [];

	/// <summary>Accessibility libraries used by the Asset (<c>wtech.Accessibility</c>).</summary>
	[JsonPropertyName("wtech.Accessibility")]
	public IReadOnlyList<string> TechAccessibility { get; init; } = [];

	/// <summary>Social logins used by the Asset (<c>wtech.Social logins</c>).</summary>
	[JsonPropertyName("wtech.Social logins")]
	public IReadOnlyList<string> TechSocialLogins { get; init; } = [];

	/// <summary>Affiliate programs used by the Asset (<c>wtech.Affiliate programs</c>).</summary>
	[JsonPropertyName("wtech.Affiliate programs")]
	public IReadOnlyList<string> TechAffiliatePrograms { get; init; } = [];

	/// <summary>Appointment scheduling libraries used by the Asset (<c>wtech.Appointment scheduling</c>).</summary>
	[JsonPropertyName("wtech.Appointment scheduling")]
	public IReadOnlyList<string> TechAppointmentScheduling { get; init; } = [];

	/// <summary>Emails used by the Asset (<c>wtech.Email</c>).</summary>
	[JsonPropertyName("wtech.Email")]
	public IReadOnlyList<string> TechEmail { get; init; } = [];

	/// <summary>Secretkeys used by the Asset (<c>wtech.secretkeys</c>).</summary>
	[JsonPropertyName("wtech.secretkeys")]
	public IReadOnlyList<string> TechSecretKeys { get; init; } = [];

	/// <summary>Whether the Asset redirects to or contains a login page (<c>wtech.has_login</c>).</summary>
	[JsonPropertyName("wtech.has_login")]
	public bool? HasLogin { get; init; }

	/// <summary>The title of the page the asset serves (<c>wtech.document_title</c>).</summary>
	[JsonPropertyName("wtech.document_title")]
	public string? DocumentTitle { get; init; }

	/// <summary>Browser fingerprinting tools (<c>wtech.Browser fingerprinting</c>).</summary>
	[JsonPropertyName("wtech.Browser fingerprinting")]
	public IReadOnlyList<string> TechBrowserFingerprinting { get; init; } = [];

	/// <summary>Buy now pay later tools (<c>wtech.Buy now pay later</c>).</summary>
	[JsonPropertyName("wtech.Buy now pay later")]
	public IReadOnlyList<string> TechBuyNowPayLater { get; init; } = [];

	/// <summary>Cart abandonment tools (<c>wtech.Cart abandonment</c>).</summary>
	[JsonPropertyName("wtech.Cart abandonment")]
	public IReadOnlyList<string> TechCartAbandonment { get; init; } = [];

	/// <summary>Content curation tools (<c>wtech.Content curation</c>).</summary>
	[JsonPropertyName("wtech.Content curation")]
	public IReadOnlyList<string> TechContentCuration { get; init; } = [];

	/// <summary>Customer data platform tools (<c>wtech.Customer data platform</c>).</summary>
	[JsonPropertyName("wtech.Customer data platform")]
	public IReadOnlyList<string> TechCustomerDataPlatform { get; init; } = [];

	/// <summary>Digital asset management tools (<c>wtech.Digital asset management</c>).</summary>
	[JsonPropertyName("wtech.Digital asset management")]
	public IReadOnlyList<string> TechDigitalAssetManagement { get; init; } = [];

	/// <summary>Feature management tools (<c>wtech.Feature management</c>).</summary>
	[JsonPropertyName("wtech.Feature management")]
	public IReadOnlyList<string> TechFeatureManagement { get; init; } = [];

	/// <summary>Geolocation tools (<c>wtech.Geolocation</c>).</summary>
	[JsonPropertyName("wtech.Geolocation")]
	public IReadOnlyList<string> TechGeolocation { get; init; } = [];

	/// <summary>Hosting info (<c>wtech.Hosting</c>).</summary>
	[JsonPropertyName("wtech.Hosting")]
	public IReadOnlyList<string> TechHosting { get; init; } = [];

	/// <summary>Loyalty &amp; rewards tools (<c>wtech.Loyalty &amp; rewards</c>).</summary>
	[JsonPropertyName("wtech.Loyalty & rewards")]
	public IReadOnlyList<string> TechLoyaltyRewards { get; init; } = [];

	/// <summary>Performance tools (<c>wtech.Performance</c>).</summary>
	[JsonPropertyName("wtech.Performance")]
	public IReadOnlyList<string> TechPerformance { get; init; } = [];

	/// <summary>Referral marketing tools (<c>wtech.Referral marketing</c>).</summary>
	[JsonPropertyName("wtech.Referral marketing")]
	public IReadOnlyList<string> TechReferralMarketing { get; init; } = [];

	/// <summary>Reservations &amp; delivery platforms (<c>wtech.Reservations &amp; delivery</c>).</summary>
	[JsonPropertyName("wtech.Reservations & delivery")]
	public IReadOnlyList<string> TechReservationsDelivery { get; init; } = [];

	/// <summary>Review tools used by the Asset (<c>wtech.Reviews</c>).</summary>
	[JsonPropertyName("wtech.Reviews")]
	public IReadOnlyList<string> TechReviews { get; init; } = [];

	/// <summary>RUM tools (<c>wtech.RUM</c>).</summary>
	[JsonPropertyName("wtech.RUM")]
	public IReadOnlyList<string> TechRealUserMonitoring { get; init; } = [];

	/// <summary>Segmentation tools (<c>wtech.Segmentation</c>).</summary>
	[JsonPropertyName("wtech.Segmentation")]
	public IReadOnlyList<string> TechSegmentation { get; init; } = [];

	/// <summary>Shipping carriers tools (<c>wtech.Shipping carriers</c>).</summary>
	[JsonPropertyName("wtech.Shipping carriers")]
	public IReadOnlyList<string> TechShippingCarriers { get; init; } = [];

	/// <summary>Translation tools (<c>wtech.Translation</c>).</summary>
	[JsonPropertyName("wtech.Translation")]
	public IReadOnlyList<string> TechTranslation { get; init; } = [];

	/// <summary>WordPress plugins tools (<c>wtech.WordPress plugins</c>).</summary>
	[JsonPropertyName("wtech.WordPress plugins")]
	public IReadOnlyList<string> TechWordPressPlugins { get; init; } = [];

	/// <summary>WordPress themes tools (<c>wtech.WordPress themes</c>).</summary>
	[JsonPropertyName("wtech.WordPress themes")]
	public IReadOnlyList<string> TechWordPressThemes { get; init; } = [];

	/// <summary>Shopify apps tools (<c>wtech.Shopify apps</c>).</summary>
	[JsonPropertyName("wtech.Shopify apps")]
	public IReadOnlyList<string> TechShopifyApps { get; init; } = [];

	/// <summary>Recruitment &amp; staffing tools (<c>wtech.Recruitment &amp; staffing</c>).</summary>
	[JsonPropertyName("wtech.Recruitment & staffing")]
	public IReadOnlyList<string> TechRecruitmentStaffing { get; init; } = [];

	/// <summary>Returns technologies (<c>wtech.Returns</c>).</summary>
	[JsonPropertyName("wtech.Returns")]
	public IReadOnlyList<string> TechReturns { get; init; } = [];

	/// <summary>Livestreaming tools (<c>wtech.Livestreaming</c>).</summary>
	[JsonPropertyName("wtech.Livestreaming")]
	public IReadOnlyList<string> TechLivestreaming { get; init; } = [];

	/// <summary>Ticket booking tools (<c>wtech.Ticket booking</c>).</summary>
	[JsonPropertyName("wtech.Ticket booking")]
	public IReadOnlyList<string> TechTicketBooking { get; init; } = [];

	/// <summary>Augmented reality tools (<c>wtech.Augmented reality</c>).</summary>
	[JsonPropertyName("wtech.Augmented reality")]
	public IReadOnlyList<string> TechAugmentedReality { get; init; } = [];

	/// <summary>Cross border ecommerce tools (<c>wtech.Cross border ecommerce</c>).</summary>
	[JsonPropertyName("wtech.Cross border ecommerce")]
	public IReadOnlyList<string> TechCrossBorderEcommerce { get; init; } = [];
}
