namespace Tenable.Api.Enclave.Models;

/// <summary>
/// A Container Security export (<c>POST public/consec/api/v1/exports/...</c>). Export filters are an
/// <see cref="QueryFilter.And"/> of <c>eq</c> or <c>exists</c> conditions on the properties each export documents.
/// </summary>
public sealed class ExportRequest : QueryRequestBase;
