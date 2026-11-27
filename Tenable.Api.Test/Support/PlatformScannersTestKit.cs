using Tenable.Api.Platform.Models.Scanners;

namespace Tenable.Api.Test.Support;

/// <summary>A scanner as Tenable lists it, shared by the scanner, scanner group and network tests.</summary>
internal static class PlatformScannersTestKit
{
	public const string ScannerJson = """
		{"creation_date": 1768385655, "distro": "es8-x86-64", "engine_version": "19.10.4", "engine_build": "201710101", "group": false,
		 "groups": [{"name": "Production Scanners", "uuid": "d4e5f6a7-b8c9-0123-def4-567890abcdef"}], "hostname": "scanner-01.example.com",
		 "id": 597670, "ip_addresses": ["192.0.2.10"], "key": "fake-linking-key", "last_connect": 1781341356,
		 "last_modification_date": 1781257290, "linked": 1, "loaded_plugin_set": "202506110237", "registration_code": "fake-code",
		 "license": {"type": "ep", "ips": 65000, "agents": 65000, "scanners": 100, "users": 10, "scanners_used": 5, "agents_used": 6,
		   "enterprise_pause": false, "evaluation": false, "expiration_date": 1893456000,
		   "apps": {"type": "consec,was", "consec": {"type": "consec", "mode": "standard", "expiration_date": 1798779599, "activation_code": "fake-consec", "max_gb": 50},
		            "was": {"type": "was", "mode": "standard", "expiration_date": 1798779599, "activation_code": "fake-was", "web_assets": 5}}},
		 "name": "Production Scanner", "network_name": "Default", "num_scans": 3, "owner": "system", "owner_id": 1, "owner_name": "system",
		 "owner_uuid": "a1b2c3d4-e5f6-7890-abcd-ef1234567890", "platform": "LINUX", "pool": false, "scan_count": 3, "shared": 1,
		 "source": "service", "status": "on", "timestamp": 1781257290, "type": "remote", "ui_build": "28", "ui_version": "10.8.4",
		 "user_permissions": 128, "uuid": "b2c3d4e5-f6a7-8901-bcde-f12345678901", "remote_uuid": "c3d4e5f6-a7b8-9012-cdef-234567890abc",
		 "supports_remote_logs": false, "supports_webapp": true, "aws_update_interval": 15, "report_frequency": 3600, "settings": {},
		 "profile_uuid": "00000000-0000-0000-0000-000000000000", "profile_name": "Default", "supports_remote_settings": true,
		 "remote_settings": [{"name": "Nessus Scanner Log Level", "setting": "backend_log_level", "type": "select",
		   "description": "Backend logging level.", "backend_reload": true, "status": "unknown", "value": "normal", "default": "normal",
		   "allowable_values": [{"value": "verbose"}, {"value": "normal"}], "min": 0}]}
		""";

	public const string ScannerListJson = $$"""{"scanners": [{{ScannerJson}}]}""";

	/// <summary>Asserts every field of <see cref="ScannerJson"/>.</summary>
	public static void ShouldBePlatformProductionScanner(this Scanner scanner)
	{
		scanner.Settings!.Value.EnumerateObject().Should().BeEmpty();
		scanner.Should().BeEquivalentTo(
			new Scanner
			{
				CreationDate = Epoch(1768385655),
				Distro = "es8-x86-64",
				EngineVersion = "19.10.4",
				EngineBuild = "201710101",
				Group = false,
				Groups = [new ScannerGroupMembership { Name = "Production Scanners", Uuid = "d4e5f6a7-b8c9-0123-def4-567890abcdef" }],
				Hostname = "scanner-01.example.com",
				Id = 597670,
				IpAddresses = ["192.0.2.10"],
				Key = "fake-linking-key",
				LastConnect = Epoch(1781341356),
				LastModificationDate = Epoch(1781257290),
				Linked = 1,
				LoadedPluginSet = "202506110237",
				RegistrationCode = "fake-code",
				License = License(),
				Name = "Production Scanner",
				NetworkName = "Default",
				NumScans = 3,
				Owner = "system",
				OwnerId = 1,
				OwnerName = "system",
				OwnerUuid = "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
				Platform = "LINUX",
				Pool = false,
				ScanCount = 3,
				Shared = 1,
				Source = "service",
				Status = "on",
				Timestamp = Epoch(1781257290),
				Type = "remote",
				UiBuild = "28",
				UiVersion = "10.8.4",
				UserPermissions = 128,
				Uuid = "b2c3d4e5-f6a7-8901-bcde-f12345678901",
				RemoteUuid = "c3d4e5f6-a7b8-9012-cdef-234567890abc",
				SupportsRemoteLogs = false,
				SupportsWebapp = true,
				AwsUpdateInterval = 15,
				ReportFrequency = 3600,
				ProfileUuid = "00000000-0000-0000-0000-000000000000",
				ProfileName = "Default",
				SupportsRemoteSettings = true,
				RemoteSettings =
				[
					new RemoteSetting
					{
						Name = "Nessus Scanner Log Level",
						Setting = "backend_log_level",
						Type = "select",
						Description = "Backend logging level.",
						BackendReload = true,
						Status = "unknown",
						Value = "normal",
						Default = "normal",
						AllowableValues = [new RemoteSettingValue { Value = "verbose" }, new RemoteSettingValue { Value = "normal" }],
						Min = 0
					}
				]
			},
			o => o.Excluding(s => s.Settings));
	}

	public static DateTimeOffset Epoch(long seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds);

	private static ScannerLicense License() => new()
	{
		Type = "ep",
		Ips = 65000,
		Agents = 65000,
		Scanners = 100,
		Users = 10,
		ScannersUsed = 5,
		AgentsUsed = 6,
		EnterprisePause = false,
		Evaluation = false,
		ExpirationDate = Epoch(1893456000),
		Apps = new ScannerLicenseApps
		{
			Type = "consec,was",
			Consec = new ScannerAppLicense { Type = "consec", Mode = "standard", ExpirationDate = Epoch(1798779599), ActivationCode = "fake-consec", MaxGb = 50 },
			Was = new ScannerAppLicense { Type = "was", Mode = "standard", ExpirationDate = Epoch(1798779599), ActivationCode = "fake-was", WebAssets = 5 }
		}
	};
}
