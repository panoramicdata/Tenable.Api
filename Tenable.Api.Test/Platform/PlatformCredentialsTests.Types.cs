using Tenable.Api.Platform.Models.Credentials;

namespace Tenable.Api.Test.Platform;

public partial class PlatformCredentialsTests
{
	private const string TypesJson = """
		{"credentials": [{"id": "Cloud Services", "category": "Cloud Services", "default_expand": false, "types": [
			{"id": "Amazon AWS", "name": "Amazon AWS", "max": 1, "expand_settings": true, "configuration": [
				{"type": "password", "name": "AWS Access Key ID", "required": true, "id": "access_key_id"},
				{"type": "select", "name": "Authentication method", "id": "auth_method", "placeholder": "Choose", "default": "Key", "alt_ids": "auth",
				"preferences": ["p1"], "options": [{"name": "Certificate", "id": "Certificate", "inputs": [
					{"type": "key-value", "name": "Certificate", "required": false, "placeholder": "-----BEGIN-----", "regex": "^-----", "hint": "PEM formatted certificate",
					"callback": "cb", "default-row-count": 3, "hide-values": true, "id": "certificate"}]}]}]}]}]}
		""";

	[Fact]
	public async Task ListTypes_GetsAndReadsTypes()
	{
		var call = await TestClient.CaptureAsync<TenableCloudClient>((c, ct) => c.Platform.Credentials.ListTypesAsync(ct), TypesJson);
		call.ShouldBe(HttpMethod.Get, "/credentials/types");

		var types = await TestClient.ReadAsync<TenableCloudClient, CredentialTypeList>((c, ct) => c.Platform.Credentials.ListTypesAsync(ct), TypesJson);
		types.Credentials.Should().ContainSingle().Which.Should().BeEquivalentTo(new CredentialCategory
		{
			Id = "Cloud Services",
			Category = "Cloud Services",
			DefaultExpand = false,
			Types =
			[
				new CredentialType
				{
					Id = "Amazon AWS",
					Name = "Amazon AWS",
					Max = 1,
					ExpandSettings = true,
					Configuration =
					[
						new CredentialSetting { Type = "password", Name = "AWS Access Key ID", Required = true, Id = "access_key_id" },
						ExpectedSelectSetting()
					]
				}
			]
		});
	}

	private static CredentialSetting ExpectedSelectSetting() => new()
	{
		Type = "select",
		Name = "Authentication method",
		Id = "auth_method",
		Placeholder = "Choose",
		Default = "Key",
		AltIds = "auth",
		Preferences = ["p1"],
		Options =
		[
			new CredentialSettingOption
			{
				Name = "Certificate",
				Id = "Certificate",
				Inputs =
				[
					new CredentialSettingInput
					{
						Type = "key-value",
						Name = "Certificate",
						Required = false,
						Placeholder = "-----BEGIN-----",
						Regex = "^-----",
						Hint = "PEM formatted certificate",
						Callback = "cb",
						DefaultRowCount = 3,
						HideValues = true,
						Id = "certificate"
					}
				]
			}
		]
	};
}
