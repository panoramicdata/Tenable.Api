using Refit;
using Tenable.Api.Platform.Models.AccessControl;

namespace Tenable.Api.Platform.Interfaces;

/// <summary>Users: accounts, roles, sign-in methods, API keys, passwords and two-factor authentication (<c>users</c>).</summary>
/// <remarks>
/// Every operation but <see cref="ListAsync"/> requires the Administrator [64] user role or the matching
/// <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL</c> privilege. User IDs are the user's UUID or numeric ID unless a parameter says otherwise.
/// </remarks>
public interface IPlatformUsers
{
	/// <summary>Gets the role of a user (<c>GET access-control/v1/users/{user_uuid}/roles</c>).</summary>
	/// <param name="userUuid">The user UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user's role.</returns>
	[Get("access-control/v1/users/{userUuid}/roles")]
	Task<UserRoleAssignment> GetRolesAsync(string userUuid, CancellationToken cancellationToken);

	/// <summary>Changes the role of a user (<c>PUT access-control/v1/users/{user_uuid}/roles</c>).</summary>
	/// <param name="userUuid">The user UUID.</param>
	/// <param name="request">The role, as a list of one UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user's new role.</returns>
	[Put("access-control/v1/users/{userUuid}/roles")]
	Task<UserRoleAssignment> UpdateRolesAsync(string userUuid, [Body] UserRoleRequest request, CancellationToken cancellationToken);

	/// <summary>Lists users (<c>GET users</c>).</summary>
	/// <param name="withRoles">
	/// <see langword="true"/> to include each user's roles in <see cref="User.RbacRoles"/>; <see langword="null"/> for
	/// Tenable's default, <see langword="false"/>.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The users; a caller without the Administrator role sees only IDs, usernames and email addresses.</returns>
	/// <remarks>Requires the Basic [16] user role or the <c>PS.ACCT_MGMT.AM_ACCESS_CONTROL_USERS.READ</c> privilege.</remarks>
	[Get("users")]
	Task<UserList> ListAsync([AliasAs("withRoles")] bool? withRoles, CancellationToken cancellationToken);

	/// <summary>Creates a user (<c>POST users</c>).</summary>
	/// <param name="request">The user.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The created user.</returns>
	[Post("users")]
	Task<User> CreateAsync([Body] UserCreateRequest request, CancellationToken cancellationToken);

	/// <summary>Gets a user (<c>GET users/{user_id}</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user.</returns>
	[Get("users/{userId}")]
	Task<User> GetAsync(string userId, CancellationToken cancellationToken);

	/// <summary>Updates a user (<c>PUT users/{user_id}</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="request">The new values.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The updated user.</returns>
	[Put("users/{userId}")]
	Task<User> UpdateAsync(string userId, [Body] UserUpdateRequest request, CancellationToken cancellationToken);

	/// <summary>Deletes a user (<c>DELETE users/{user_id}</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="successorUserUuid">
	/// The UUID of the user to give the deleted user's objects to, or <see langword="null"/>. Web App Scanning scans are not
	/// reassigned; move them first.
	/// </param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the user is deleted.</returns>
	[Delete("users/{userId}")]
	Task DeleteAsync(string userId, [AliasAs("successor_user_uuid")] string? successorUserUuid, CancellationToken cancellationToken);

	/// <summary>Gets how a user may sign in (<c>GET users/{user_id}/authorizations</c>).</summary>
	/// <param name="userId">The user UUID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user's sign-in methods.</returns>
	[Get("users/{userId}/authorizations")]
	Task<UserAuthorizations> GetAuthorizationsAsync(string userId, CancellationToken cancellationToken);

	/// <summary>Grants or revokes a user's sign-in methods (<c>PUT users/{user_id}/authorizations</c>).</summary>
	/// <param name="userId">The user UUID; not the current user.</param>
	/// <param name="request">The sign-in methods.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the methods are saved.</returns>
	[Put("users/{userId}/authorizations")]
	Task UpdateAuthorizationsAsync(string userId, [Body] UserAuthorizationsRequest request, CancellationToken cancellationToken);

	/// <summary>Enables or disables a user account (<c>PUT users/{user_id}/enabled</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="request">Whether to enable the account.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The user, as far as Tenable returns it.</returns>
	/// <remarks>The definition documents a user schema, but its example holds only <see cref="User.ObjectType"/>; expect few fields.</remarks>
	[Put("users/{userId}/enabled")]
	Task<User> SetEnabledAsync(string userId, [Body] UserEnabledRequest request, CancellationToken cancellationToken);

	/// <summary>Generates new API keys for a user, replacing the current ones (<c>PUT users/{user_id}/keys</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The new keys; treat them as secrets.</returns>
	/// <remarks>The user's old keys stop working at once, which breaks any integration still using them.</remarks>
	[Put("users/{userId}/keys")]
	Task<UserApiKeys> GenerateKeysAsync(string userId, CancellationToken cancellationToken);

	/// <summary>Sets a user's two-factor authentication settings (<c>PUT users/{user_id}/two-factor</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="request">The settings.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the settings are saved.</returns>
	/// <remarks>The last step of enabling two-factor authentication, after <see cref="SendVerificationAsync"/> and <see cref="VerifyCodeAsync"/>.</remarks>
	[Put("users/{userId}/two-factor")]
	Task UpdateTwoFactorAsync(string userId, [Body] TwoFactorSettingsRequest request, CancellationToken cancellationToken);

	/// <summary>Sends a one-time verification code to a phone (<c>POST users/{user_id}/two-factor/send-verification</c>).</summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="request">The phone number.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the code is sent.</returns>
	/// <remarks>The first step of enabling two-factor authentication.</remarks>
	[Post("users/{userId}/two-factor/send-verification")]
	Task SendVerificationAsync(string userId, [Body] TwoFactorPhoneRequest request, CancellationToken cancellationToken);

	/// <summary>
	/// Checks the verification code sent to a phone, which enables two-factor authentication
	/// (<c>POST users/{user_id}/two-factor/verify-code</c>).
	/// </summary>
	/// <param name="userId">The user UUID or ID.</param>
	/// <param name="request">The code.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the code is accepted.</returns>
	[Post("users/{userId}/two-factor/verify-code")]
	Task VerifyCodeAsync(string userId, [Body] TwoFactorCodeRequest request, CancellationToken cancellationToken);

	/// <summary>Changes a user's password (<c>PUT users/{user_uuid}/chpasswd</c>).</summary>
	/// <param name="userUuid">The user UUID.</param>
	/// <param name="request">The new password.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A task that completes when the password is changed.</returns>
	/// <remarks>Also resets the user's failed sign-in count and lockout.</remarks>
	[Put("users/{userUuid}/chpasswd")]
	Task ChangePasswordAsync(string userUuid, [Body] UserPasswordRequest request, CancellationToken cancellationToken);
}
