namespace Tenable.Api.Enclave.Models;

/// <summary>How much of each licensed Enclave product is in use (<c>GET public/platform/ls/api/v1/license/utilization</c>).</summary>
public sealed class LicenseUtilization : LicenseBase<LicenseBladeUtilization>;
