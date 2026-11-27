using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>The categories that group the checkers (<c>api/categories</c>).</summary>
public interface IIdentityExposureCategories
{
	/// <summary>Lists the categories (<c>GET api/categories</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The categories.</returns>
	[Get("api/categories")]
	Task<IReadOnlyList<Category>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Gets a category (<c>GET api/categories/{id}</c>).</summary>
	/// <param name="id">The category ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The category.</returns>
	[Get("api/categories/{id}")]
	Task<Category> GetAsync(int id, CancellationToken cancellationToken);
}
