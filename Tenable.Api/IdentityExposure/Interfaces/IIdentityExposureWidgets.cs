using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The widgets of a dashboard, and what each shows (<c>api/dashboards/{dashboardId}/widgets</c>).</summary>
/// <remarks>Every operation requires <c>read:directory</c>.</remarks>
public interface IIdentityExposureWidgets
{
	/// <summary>Lists the widgets of a dashboard (<c>GET api/dashboards/{dashboardId}/widgets</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The widgets.</returns>
	[Get("api/dashboards/{dashboardId}/widgets")]
	Task<IReadOnlyList<Widget>> ListAsync(int dashboardId, CancellationToken cancellationToken);

	/// <summary>Adds a widget to a dashboard (<c>POST api/dashboards/{dashboardId}/widgets</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="request">The position, size and title.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created widget.</returns>
	/// <remarks>Requires <c>create:widget</c>. Set what it shows with <see cref="SetOptionsAsync"/>.</remarks>
	[Post("api/dashboards/{dashboardId}/widgets")]
	Task<Widget> CreateAsync(int dashboardId, [Body] WidgetCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a widget (<c>GET api/dashboards/{dashboardId}/widgets/{id}</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="id">The widget ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The widget.</returns>
	[Get("api/dashboards/{dashboardId}/widgets/{id}")]
	Task<Widget> GetAsync(int dashboardId, int id, CancellationToken cancellationToken);

	/// <summary>Moves, resizes or renames a widget (<c>PATCH api/dashboards/{dashboardId}/widgets/{id}</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="id">The widget ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated widget.</returns>
	/// <remarks>Requires <c>edit:widget</c>.</remarks>
	[Patch("api/dashboards/{dashboardId}/widgets/{id}")]
	Task<Widget> UpdateAsync(int dashboardId, int id, [Body] WidgetUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a widget (<c>DELETE api/dashboards/{dashboardId}/widgets/{id}</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="id">The widget ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the widget is deleted.</returns>
	/// <remarks>Requires <c>create:widget</c>.</remarks>
	[Delete("api/dashboards/{dashboardId}/widgets/{id}")]
	Task DeleteAsync(int dashboardId, int id, CancellationToken cancellationToken);

	/// <summary>Gets what a widget shows (<c>GET api/dashboards/{dashboardId}/widgets/{id}/options</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="id">The widget ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The chart type and data series.</returns>
	[Get("api/dashboards/{dashboardId}/widgets/{id}/options")]
	Task<WidgetOptions> GetOptionsAsync(int dashboardId, int id, CancellationToken cancellationToken);

	/// <summary>Sets what a widget shows (<c>PUT api/dashboards/{dashboardId}/widgets/{id}/options</c>).</summary>
	/// <param name="dashboardId">The dashboard ID.</param>
	/// <param name="id">The widget ID.</param>
	/// <param name="options">The chart type and data series.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the options are saved.</returns>
	/// <remarks>Requires <c>edit:widget</c>.</remarks>
	[Put("api/dashboards/{dashboardId}/widgets/{id}/options")]
	Task SetOptionsAsync(int dashboardId, int id, [Body] WidgetOptions options, CancellationToken cancellationToken);
}
