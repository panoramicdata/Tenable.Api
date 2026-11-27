using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Tenable.Api;

/// <summary>Creates the network handler every client sends through.</summary>
internal static class TenableTransport
{
	/// <summary>
	/// How long an idle pooled connection is kept. Servers and load balancers close idle keep-alive connections after a few
	/// seconds; reusing one already closed fails with "connection forcibly closed" mid-request, so connections are dropped
	/// first.
	/// </summary>
	internal static readonly TimeSpan PooledConnectionIdleTimeout = TimeSpan.FromSeconds(5);

	/// <summary>How long any pooled connection is kept, so DNS changes (for example a load balancer move) are picked up.</summary>
	internal static readonly TimeSpan PooledConnectionLifetime = TimeSpan.FromMinutes(5);

	internal static SocketsHttpHandler Create(TenableClientOptions options)
	{
		ArgumentNullException.ThrowIfNull(options);
		return Create(options.ServerCertificateValidationCallback, options.TrustedServerCertificateThumbprint);
	}

	/// <summary>
	/// Creates the network handler: <paramref name="validationCallback"/> when set, else trust for the certificate with
	/// <paramref name="trustedThumbprint"/> (SHA-256) on top of normal validation. Validation is never disabled.
	/// </summary>
	internal static SocketsHttpHandler Create(
		Func<X509Certificate2?, X509Chain?, SslPolicyErrors, bool>? validationCallback,
		string? trustedThumbprint)
	{
		var handler = new SocketsHttpHandler
		{
			PooledConnectionIdleTimeout = PooledConnectionIdleTimeout,
			PooledConnectionLifetime = PooledConnectionLifetime
		};
		var callback = validationCallback ?? PinnedCallback(NormalizeThumbprint(trustedThumbprint));
		if (callback is not null)
		{
			// The sender is the SslStream, not the request, so the callback is not given one.
			handler.SslOptions.RemoteCertificateValidationCallback = (_, certificate, chain, errors)
				=> callback(AsCertificate2(certificate), chain, errors);
		}

		return handler;
	}

	/// <summary>TLS hands over an <see cref="X509Certificate2"/>; anything else is loaded as one.</summary>
	internal static X509Certificate2? AsCertificate2(X509Certificate? certificate)
		=> certificate switch
		{
			null => null,
			X509Certificate2 certificate2 => certificate2,
			_ => X509CertificateLoader.LoadCertificate(certificate.GetRawCertData())
		};

	private static Func<X509Certificate2?, X509Chain?, SslPolicyErrors, bool>? PinnedCallback(string? pinned)
		=> pinned is null
			? null
			: (certificate, _, errors) => errors == SslPolicyErrors.None
				|| (certificate is not null
					&& string.Equals(certificate.GetCertHashString(HashAlgorithmName.SHA256), pinned, StringComparison.OrdinalIgnoreCase));

	/// <summary>
	/// The hex digits of <paramref name="thumbprint"/> (case and separators ignored), or <see langword="null"/> when it is
	/// empty. Options validation requires 64 of them (SHA-256); a pin of any other length matches no certificate.
	/// </summary>
	internal static string? NormalizeThumbprint(string? thumbprint)
		=> string.IsNullOrWhiteSpace(thumbprint) ? null : new string([.. thumbprint.Where(Uri.IsHexDigit)]);
}
