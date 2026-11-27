using Tenable.Api.Platform.Models.Agents;

namespace Tenable.Api.Test.Support;

/// <summary>Canned agents and bulk tasks shared by the Platform agent tests, and what they read as.</summary>
internal static class PlatformAgentsTestKit
{
	/// <summary>One agent with every field, as getting one agent returns it.</summary>
	public const string AgentJson = """
		{"id": 643, "uuid": "d59d1f5b-f775-4061-9e36-fae22ab7518f", "name": "DESKTOP-1", "platform": "WINDOWS", "distro": "win-x86-64",
		"ip": "192.0.2.57", "last_scanned": 1761008451, "plugin_feed_id": "202408191220", "core_build": "2391", "core_version": "10.8.0",
		"linked_on": 1752616762, "last_connect": 1767189739, "status": "off", "groups": [{"name": "North America Agents", "id": 8}],
		"aws_public_ipv4": "203.0.113.17", "aws_public_hostname": "ec2-203-0-113-17.compute-1.amazonaws.com", "aws_instance_id": "i-0123456789abcdef0",
		"aws_account_id": "123456789012", "supports_remote_logs": false, "network_uuid": "00000000-0000-0000-0000-000000000000", "network_name": "Default",
		"profile_uuid": "00000000-0000-0000-0000-000000000001", "profile_name": "Default", "supports_remote_settings": true, "restart_pending": false,
		"remote_settings": [{"name": "Maximum Scans Per Day", "setting": "maximum_scans_per_day", "type": "select", "description": "The most scans a day.",
			"min": 1, "max": 48, "backend_reload": true, "service_restart": false, "status": "current", "value": "10", "default": "10",
			"allowable_values": [{"value": "ga", "label": "Keep up to date with GA releases."}]}],
		"asset_uuid": "3c1a9cf3-33a2-45ae-b99d-9a1500045d4f", "health": 20, "health_state_name": "CRITICAL",
		"health_events": [{"identifier": 201, "state": 0, "state_time": 1786032875000, "details": "Plugin update was successful.", "muted": false,
			"state_name": "HEALTHY", "identifier_name": "PLUGIN_UPDATE", "previous_state": 10, "previous_state_name": "WARNING",
			"previous_state_time": 1786032320000, "previous_details": "Plugin update failed."}],
		"safe_mode": 2, "last_safe_mode": 1771606459310, "fredi_status": true, "runtime_scanning_health": -1, "nessus_scanning_health": 0}
		""";

	/// <summary>A bulk task as Tenable reports it.</summary>
	public const string BulkTaskJson = """
		{"task_id": "7aaae2f3-544d-497f-b0f0-447d03d7cd55", "container_uuid": "3cc182bb-b8ba-4025-9e59-9a81b8a64d5a", "status": "COMPLETED",
		"message": "3 items completed, 0 failed.", "start_time": 1764957087496, "last_update_time": 1764957087521, "end_time": 1764957087522,
		"total_work_units": 3, "total_work_units_completed": 3, "completion_percentage": 100}
		""";

	/// <summary>What <see cref="AgentJson"/> reads as.</summary>
	public static Agent ExpectedAgent() => new()
	{
		Id = 643,
		Uuid = "d59d1f5b-f775-4061-9e36-fae22ab7518f",
		Name = "DESKTOP-1",
		Platform = "WINDOWS",
		Distro = "win-x86-64",
		Ip = "192.0.2.57",
		LastScanned = DateTimeOffset.FromUnixTimeSeconds(1761008451),
		PluginFeedId = "202408191220",
		CoreBuild = "2391",
		CoreVersion = "10.8.0",
		LinkedOn = DateTimeOffset.FromUnixTimeSeconds(1752616762),
		LastConnect = DateTimeOffset.FromUnixTimeSeconds(1767189739),
		Status = AgentStatus.Off,
		Groups = [new AgentGroupSummary { Name = "North America Agents", Id = 8 }],
		AwsPublicIpv4 = "203.0.113.17",
		AwsPublicHostname = "ec2-203-0-113-17.compute-1.amazonaws.com",
		AwsInstanceId = "i-0123456789abcdef0",
		AwsAccountId = "123456789012",
		SupportsRemoteLogs = false,
		NetworkUuid = "00000000-0000-0000-0000-000000000000",
		NetworkName = "Default",
		ProfileUuid = "00000000-0000-0000-0000-000000000001",
		ProfileName = "Default",
		SupportsRemoteSettings = true,
		RestartPending = false,
		RemoteSettings = [ExpectedRemoteSetting()],
		AssetUuid = "3c1a9cf3-33a2-45ae-b99d-9a1500045d4f",
		Health = 20,
		HealthStateName = "CRITICAL",
		HealthEvents = [ExpectedHealthEvent()],
		SafeMode = 2,
		LastSafeMode = 1771606459310,
		FrediStatus = true,
		RuntimeScanningHealth = -1,
		NessusScanningHealth = 0
	};

	/// <summary>What <see cref="BulkTaskJson"/> reads as.</summary>
	public static AgentBulkTask ExpectedBulkTask() => new()
	{
		TaskId = "7aaae2f3-544d-497f-b0f0-447d03d7cd55",
		ContainerUuid = "3cc182bb-b8ba-4025-9e59-9a81b8a64d5a",
		Status = "COMPLETED",
		Message = "3 items completed, 0 failed.",
		StartTime = 1764957087496,
		LastUpdateTime = 1764957087521,
		EndTime = 1764957087522,
		TotalWorkUnits = 3,
		TotalWorkUnitsCompleted = 3,
		CompletionPercentage = 100
	};

	private static AgentRemoteSetting ExpectedRemoteSetting() => new()
	{
		Name = "Maximum Scans Per Day",
		Setting = "maximum_scans_per_day",
		Type = "select",
		Description = "The most scans a day.",
		Min = 1,
		Max = 48,
		BackendReload = true,
		ServiceRestart = false,
		Status = "current",
		Value = "10",
		Default = "10",
		AllowableValues = [new AgentSettingValue { Value = "ga", Label = "Keep up to date with GA releases." }]
	};

	private static AgentHealthEvent ExpectedHealthEvent() => new()
	{
		Identifier = 201,
		State = 0,
		StateTime = 1786032875000,
		Details = "Plugin update was successful.",
		Muted = false,
		StateName = "HEALTHY",
		IdentifierName = "PLUGIN_UPDATE",
		PreviousState = 10,
		PreviousStateName = "WARNING",
		PreviousStateTime = 1786032320000,
		PreviousDetails = "Plugin update failed."
	};
}
