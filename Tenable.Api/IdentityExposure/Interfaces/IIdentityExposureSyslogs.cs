using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Syslog notifiers: the servers messages about events go to (<c>api/syslogs</c>).</summary>
public interface IIdentityExposureSyslogs
{
	/// <summary>Lists the Syslog notifiers (<c>GET api/syslogs</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The Syslog notifiers.</returns>
	/// <remarks>Requires <c>read:syslog</c>.</remarks>
	[Get("api/syslogs")]
	Task<IReadOnlyList<Syslog>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates Syslog notifiers (<c>POST api/syslogs</c>).</summary>
	/// <param name="notifiers">The notifiers to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created notifiers.</returns>
	/// <remarks>Requires <c>create:syslog</c>, <c>read:profile</c> and <c>read:checker</c>.</remarks>
	[Post("api/syslogs")]
	Task<IReadOnlyList<Syslog>> CreateAsync([Body] IReadOnlyList<SyslogCreateRequest> notifiers, CancellationToken cancellationToken);

	/// <summary>Gets a Syslog notifier (<c>GET api/syslogs/{id}</c>).</summary>
	/// <param name="id">The Syslog notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The Syslog notifier.</returns>
	/// <remarks>Requires <c>read:syslog</c>.</remarks>
	[Get("api/syslogs/{id}")]
	Task<Syslog> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Changes a Syslog notifier (<c>PATCH api/syslogs/{id}</c>).</summary>
	/// <param name="id">The Syslog notifier ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated Syslog notifier.</returns>
	/// <remarks>Requires <c>edit:syslog</c>.</remarks>
	[Patch("api/syslogs/{id}")]
	Task<Syslog> UpdateAsync(int id, [Body] SyslogUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a Syslog notifier (<c>DELETE api/syslogs/{id}</c>).</summary>
	/// <param name="id">The Syslog notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the notifier is deleted.</returns>
	/// <remarks>Requires <c>create:syslog</c>.</remarks>
	[Delete("api/syslogs/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Sends a test message with settings that are not saved (<c>POST api/syslogs/test-message</c>).</summary>
	/// <param name="request">The notifier settings to test.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the message is sent.</returns>
	/// <remarks>Requires <c>create:syslog</c>. Sends a real message to the server.</remarks>
	[Post("api/syslogs/test-message")]
	Task SendTestAsync([Body] SyslogTestRequest request, CancellationToken cancellationToken);

	/// <summary>Sends a test message with a saved notifier (<c>GET api/syslogs/test-message/{id}</c>).</summary>
	/// <param name="id">The Syslog notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the message is sent.</returns>
	/// <remarks>
	/// Requires <c>read:syslog</c>. <b>Caution:</b> this GET sends a real message, and a read-only client does not refuse it,
	/// because read-only mode lets every GET through.
	/// </remarks>
	[Get("api/syslogs/test-message/{id}")]
	Task SendSavedTestAsync(int id, CancellationToken cancellationToken);
}
