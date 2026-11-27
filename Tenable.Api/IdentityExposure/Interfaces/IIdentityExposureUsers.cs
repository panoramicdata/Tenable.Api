using Refit;
using Tenable.Api.IdentityExposure.Models;

namespace Tenable.Api.IdentityExposure.Interfaces;

/// <summary>User accounts, their roles, and signing in and out (<c>api/users</c>, <c>api/login</c>, <c>api/logout</c>).</summary>
public interface IIdentityExposureUsers
{
	/// <summary>Signs in with an email address and password (<c>POST api/login</c>).</summary>
	/// <param name="request">The credentials.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A session token, and whether the password must be reset.</returns>
	/// <remarks>The client already authenticates with its API key; this is for callers that need a session token.</remarks>
	[Post("api/login")]
	Task<LoginResult> LoginAsync([Body] LoginRequest request, CancellationToken cancellationToken);

	/// <summary>Signs out of the current session (<c>POST api/logout</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the session ends.</returns>
	[Post("api/logout")]
	Task LogoutAsync(CancellationToken cancellationToken);

	/// <summary>Lists the users (<c>GET api/users</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The users.</returns>
	[Get("api/users")]
	Task<IReadOnlyList<User>> ListAsync(CancellationToken cancellationToken);

	/// <summary>Creates users (<c>POST api/users</c>).</summary>
	/// <param name="users">The users to create.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created users.</returns>
	/// <remarks>Requires <c>create:user</c>.</remarks>
	[Post("api/users")]
	Task<IReadOnlyList<User>> CreateAsync([Body] IReadOnlyList<UserCreateRequest> users, CancellationToken cancellationToken);

	/// <summary>Gets a user (<c>GET api/users/{id}</c>).</summary>
	/// <param name="id">The user ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user.</returns>
	/// <remarks>Requires <c>read:user</c>.</remarks>
	[Get("api/users/{id}")]
	Task<User> GetAsync(int id, CancellationToken cancellationToken);

	/// <summary>Changes a user (<c>PATCH api/users/{id}</c>).</summary>
	/// <param name="id">The user ID.</param>
	/// <param name="request">The changes.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated user.</returns>
	/// <remarks>Requires <c>edit:user</c>.</remarks>
	[Patch("api/users/{id}")]
	Task<User> UpdateAsync(int id, [Body] UserUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a user (<c>DELETE api/users/{id}</c>).</summary>
	/// <param name="id">The user ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the user is deleted.</returns>
	/// <remarks>Requires <c>create:user</c>.</remarks>
	[Delete("api/users/{id}")]
	Task DeleteAsync(int id, CancellationToken cancellationToken);

	/// <summary>Replaces the roles of a user (<c>PUT api/users/{id}/roles</c>).</summary>
	/// <param name="id">The user ID.</param>
	/// <param name="request">Every role the user is to hold.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user's roles.</returns>
	/// <remarks>Requires <c>edit:user</c>.</remarks>
	[Put("api/users/{id}/roles")]
	Task<UserRoles> SetRolesAsync(int id, [Body] UserRoles request, CancellationToken cancellationToken);

	/// <summary>Changes the current user's password (<c>PATCH api/users/password</c>).</summary>
	/// <param name="request">The old and new passwords.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the password is changed.</returns>
	/// <remarks>Not available with a Tenable One license, where Tenable Vulnerability Management manages authentication.</remarks>
	[Patch("api/users/password")]
	Task ChangePasswordAsync([Body] PasswordChangeRequest request, CancellationToken cancellationToken);

	/// <summary>Gets the current user, with their roles and permissions (<c>GET api/users/whoami</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The current user.</returns>
	[Get("api/users/whoami")]
	Task<CurrentUser> WhoAmIAsync(CancellationToken cancellationToken);
}
