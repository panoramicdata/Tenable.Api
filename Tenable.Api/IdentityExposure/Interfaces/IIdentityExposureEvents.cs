using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>Events: the changes to AD objects that Identity Exposure records (<c>api/events/search</c>, <c>.../events/{id}</c>).</summary>
/// <remarks>Every operation requires <c>read:directory</c>.</remarks>
public interface IIdentityExposureEvents
{
	/// <summary>Gets an event of a directory (<c>GET api/directories/{directoryId}/events/{id}</c>).</summary>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The event ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The event.</returns>
	[Get("api/directories/{directoryId}/events/{id}")]
	Task<AdEvent> GetAsync(int directoryId, long id, CancellationToken cancellationToken);

	/// <summary>Searches the events of a security profile (<c>POST api/events/search</c>, read-only).</summary>
	/// <param name="request">The expression, profile, directories, dates and order.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The events.</returns>
	[Post("api/events/search")]
	Task<IReadOnlyList<AdEvent>> SearchAsync([Body] EventSearchRequest request, CancellationToken cancellationToken);

	/// <summary>Gets an event of a directory of an infrastructure (<c>GET api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{id}</c>).</summary>
	/// <param name="infrastructureId">The infrastructure (forest) ID.</param>
	/// <param name="directoryId">The directory (domain) ID.</param>
	/// <param name="id">The event ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The event.</returns>
	[Get("api/infrastructures/{infrastructureId}/directories/{directoryId}/events/{id}")]
	Task<AdEvent> GetByInfrastructureAsync(int infrastructureId, int directoryId, long id, CancellationToken cancellationToken);
}
