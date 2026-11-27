using Refit;
using Tenable.Api.WebAppScanning.Models;

namespace Tenable.Api.WebAppScanning.Interfaces;

/// <summary>Tenable-provided and user-defined Web App Scanning templates (<c>was/v2/templates/...</c>, <c>was/v2/user-templates/...</c>).</summary>
public interface IWasTemplates
{
	/// <summary>Lists the Tenable-provided templates (<c>GET was/v2/templates</c>).</summary>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of templates.</returns>
	[Get("was/v2/templates")]
	Task<WasPage<WasTemplate>> ListAsync([Query] WasPageOptions? options, CancellationToken cancellationToken);

	/// <summary>Gets a Tenable-provided template (<c>GET was/v2/templates/{template_id}</c>).</summary>
	/// <param name="templateId">The template UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The template.</returns>
	[Get("was/v2/templates/{templateId}")]
	Task<WasTemplate> GetAsync(Guid templateId, CancellationToken cancellationToken);

	/// <summary>Searches the user-defined templates (<c>POST was/v2/user-templates/search</c>, read-only).</summary>
	/// <param name="options">Paging and sorting; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="filter">The filter; an empty <see cref="WasFilter"/> matches every template.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of user-defined templates.</returns>
	[Post("was/v2/user-templates/search")]
	Task<WasPage<WasUserTemplate>> SearchUserTemplatesAsync([Query] WasPageOptions? options, [Body] WasFilter filter, CancellationToken cancellationToken);

	/// <summary>Gets a user-defined template (<c>GET was/v2/user-templates/{user_template_id}</c>).</summary>
	/// <param name="userTemplateId">The user-defined template UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The template.</returns>
	[Get("was/v2/user-templates/{userTemplateId}")]
	Task<WasUserTemplate> GetUserTemplateAsync(Guid userTemplateId, CancellationToken cancellationToken);

	/// <summary>Updates a user-defined template (<c>PUT was/v2/user-templates/{user_template_id}</c>).</summary>
	/// <param name="userTemplateId">The user-defined template UUID.</param>
	/// <param name="request">The template.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated template.</returns>
	[Put("was/v2/user-templates/{userTemplateId}")]
	Task<WasUserTemplate> UpdateUserTemplateAsync(Guid userTemplateId, [Body] WasUserTemplateRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Deletes a user-defined template (<c>DELETE was/v2/user-templates/{user_template_id}</c>). Refused while scan
	/// configurations use it.
	/// </summary>
	/// <param name="userTemplateId">The user-defined template UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when Tenable has accepted the deletion.</returns>
	[Delete("was/v2/user-templates/{userTemplateId}")]
	Task DeleteUserTemplateAsync(Guid userTemplateId, CancellationToken cancellationToken);
}
