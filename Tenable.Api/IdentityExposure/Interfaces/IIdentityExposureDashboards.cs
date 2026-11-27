using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The current user's dashboards (<c>api/dashboards</c>).</summary>
public interface IIdentityExposureDashboards
{
	/// <summary>Lists the dashboards (<c>GET api/dashboards</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The dashboards.</returns>
	[Get("api/dashboards")]
	Task<IReadOnlyList<Dashboard>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates a dashboard (<c>POST api/dashboards</c>).</summary>
	/// <param name="request">The name and display order.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created dashboard.</returns>
	/// <remarks>Requires <c>create:dashboard</c>.</remarks>
	[Post("api/dashboards")]
	Task<Dashboard> CreateAsync([Body] DashboardCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a dashboard (<c>GET api/dashboards/{id}</c>); users can read only their own.</summary>
	/// <param name="id">The dashboard ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The dashboard.</returns>
	[Get("api/dashboards/{id}")]
	Task<Dashboard> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Renames or reorders a dashboard (<c>PATCH api/dashboards/{id}</c>).</summary>
	/// <param name="id">The dashboard ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated dashboard.</returns>
	/// <remarks>Requires <c>edit:dashboard</c>.</remarks>
	[Patch("api/dashboards/{id}")]
	Task<Dashboard> UpdateAsync(int id, [Body] DashboardUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a dashboard and all of its widgets (<c>DELETE api/dashboards/{id}</c>).</summary>
	/// <param name="id">The dashboard ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the dashboard is deleted.</returns>
	/// <remarks>Requires <c>create:dashboard</c>.</remarks>
	[Delete("api/dashboards/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);
}
