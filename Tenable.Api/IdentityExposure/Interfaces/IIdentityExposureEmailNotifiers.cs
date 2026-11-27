using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Email notifiers: who is emailed about deviances, attacks and health checks (<c>api/email-notifiers</c>).</summary>
public interface IIdentityExposureEmailNotifiers
{
	/// <summary>Lists the email notifiers (<c>GET api/email-notifiers</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The email notifiers.</returns>
	/// <remarks>Requires <c>read:email-notifier</c>.</remarks>
	[Get("api/email-notifiers")]
	Task<IReadOnlyList<EmailNotifier>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates email notifiers (<c>POST api/email-notifiers</c>).</summary>
	/// <param name="notifiers">The notifiers to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created notifiers.</returns>
	/// <remarks>Requires <c>create:email-notifier</c> and <c>read:checker</c>.</remarks>
	[Post("api/email-notifiers")]
	Task<IReadOnlyList<EmailNotifier>> CreateAsync([Body] IReadOnlyList<EmailNotifierCreateRequest> notifiers, CancellationToken cancellationToken);

	/// <summary>Gets an email notifier (<c>GET api/email-notifiers/{id}</c>).</summary>
	/// <param name="id">The email notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The email notifier.</returns>
	/// <remarks>Requires <c>read:email-notifier</c>.</remarks>
	[Get("api/email-notifiers/{id}")]
	Task<EmailNotifier> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Changes an email notifier (<c>PATCH api/email-notifiers/{id}</c>).</summary>
	/// <param name="id">The email notifier ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated email notifier.</returns>
	/// <remarks>Requires <c>edit:email-notifier</c>.</remarks>
	[Patch("api/email-notifiers/{id}")]
	Task<EmailNotifier> UpdateAsync(int id, [Body] EmailNotifierUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes an email notifier (<c>DELETE api/email-notifiers/{id}</c>).</summary>
	/// <param name="id">The email notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the notifier is deleted.</returns>
	/// <remarks>Requires <c>create:email-notifier</c>.</remarks>
	[Delete("api/email-notifiers/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Sends a test email with settings that are not saved (<c>POST api/email-notifiers/test-message</c>).</summary>
	/// <param name="request">The notifier settings to test.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the message is sent.</returns>
	/// <remarks>Requires <c>create:email-notifier</c>. Sends a real email.</remarks>
	[Post("api/email-notifiers/test-message")]
	Task SendTestAsync([Body] EmailNotifierTestRequest request, CancellationToken cancellationToken);

	/// <summary>Sends a test email with a saved notifier (<c>GET api/email-notifiers/test-message/{id}</c>).</summary>
	/// <param name="id">The email notifier ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the message is sent.</returns>
	/// <remarks>
	/// Requires <c>read:email-notifier</c>. <b>Caution:</b> this GET sends a real email, and a read-only client does not
	/// refuse it, because read-only mode lets every GET through.
	/// </remarks>
	[Get("api/email-notifiers/test-message/{id}")]
	Task SendSavedTestAsync(int id, CancellationToken cancellationToken);
}
