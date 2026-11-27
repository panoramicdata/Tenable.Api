namespace Tenable.Api.Enclave.Models;

/// <summary>
/// Changes the Container Security asset age-out settings (<c>PATCH public/consec/api/v1/global-settings/asset-age-out</c>);
/// fields left <see langword="null"/> are not sent.
/// </summary>
public sealed class AssetAgeOutUpdateRequest : AssetAgeOutSettingsBase;
