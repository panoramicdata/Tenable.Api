using System.Text.Json;
using AwesomeAssertions.Equivalency;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.Test.ExposureManagement;

internal static class ExposureAttackPathsTestsData
{
	internal const string NodeJson = """
		{"name": "host01", "description": "A Windows host", "_builtin": false, "whencreated": 1780792345, "acr": 7.5, "aes": 812, "avr": 6.1,
		"apa_aes": 790, "asset_id": "a1b2c3d4-0000-4000-8000-000000000002", "last_scanned": 1782649050, "last_observed": 1782649051,
		"last_licensed": 1782649052, "sensors": ["NESSUS"], "sources": [{"name": "host01", "fullname": "host01.example.com", "id": "3854",
		"labels": ["Asset"], "isCrownJewel": true, "vulnerability_id": "CVE-2013-3900", "asset_id": "a1b2c3d4-0000-4000-8000-000000000002"}]}
		""";

	internal static readonly string VectorJson = $$$"""
		{"vector_id": "F5DF0174D274CDB976CF6B83B9725829", "name": "Attacker gains access to a Domain Administrator account",
		"summary": "An attacker escalates privileges.", "is_new": true, "priority": 10, "path_status": "to_do", "first_aes": 812, "last_acr": 10,
		"findings_names": ["SMB Signing not required"],
		"path": {"start": {{{NodeJson}}}, "end": {{{NodeJson}}}, "segments": [{"start": {{{NodeJson}}}, "end": {{{NodeJson}}},
			"relationship": {"id": 77, "start": 4759, "end": 3854, "type": "AdminTo", "properties": {"weight": 2} } }]},
		"techniques": [{"id": 12850, "name": "Windows Management Instrumentation", "full_name": "WMI", "technique": "T1047", "external_id": "T1047",
			"target": "host01", "asset_id": "", "procedure_uuid": "a1b2c3d4-0000-4000-8000-000000000003", "apa_weight": 0.5, "source_information": "NESSUS",
			"labels": ["Procedure"], "nodes": [4759, 3854], "weaknessesIds": ["CVE-2013-3900"], "mitigations": [],
			"method": {"_id": 12850, "uuid": "b1", "name": "WMI execution", "status": "to_do", "state": "open", "vector_count": 4, "priority_score": 7.5,
			"source_information": "NESSUS", "metadata": {"origin": "apa"}, "_updated": 1782649050}}],
		"nodes": [{"id": 4759, "name": "user01", "full_name": "EXAMPLE\\user01", "asset_id": "a1b2c3d4-0000-4000-8000-000000000001",
			"labels": ["Asset", "ServiceAccount"], "mitigations": []}],
		"graph_node": {"_id": 14935, "_labels": ["Vector"], "_created": 1780792345, "_changed": 1782649050, "_actual": 1789475343, "type": "Vector",
			"display_type": "Vector", "name": "Path", "full_name": "F5DF0174D274CDB976CF6B83B9725829", "summary": "Escalation",
			"vector_id": "F5DF0174D274CDB976CF6B83B9725829", "asset_ids": "a1,a2", "path_status": "to_do", "priority": 10, "is_crown_jewel": true,
			"has_mitigation": false, "mitigations": [], "providers": ["NESSUS"], "related_nodes": ["{\"name\":\"user01\"}"]},
		"mitigations": [{"name": "Disable WMI"}]}
		""";

	internal const string TechniqueJson = """
		{"serial_id": 24041, "mitre_id": "T1021.001", "name": "Remote Desktop Protocol", "technique_name": "Remote Desktop Protocol-24041",
		"priority": "high", "state": "open", "status": "to_do", "created": "2025-04-15T20:32:54Z", "last_updated_at": "2026-02-10T12:48:31.387",
		"vector_count": 43, "total_vector_count": 95, "critical_assets_count": 22, "total_critical_assets_count": 23, "tactics": ["Lateral Movement"],
		"tools": ["Empire"], "malwares": ["Ryuk"], "mitigations": ["M1035"], "groups": ["Wizard Spider"], "assets_ids": ["a1"], "detection_ids": ["NESSUS:71246"],
		"weaknesses_ids": ["CVE-2013-3900"],
		"source_information": [{"id": "nessus:71246", "type": "nessus plugin", "asset_id": "a1", "provider_code": "NESSUS", "provider_detection_id": "71246",
			"plugin_name": "Enumerate Local Group Memberships", "detection_code": "ELGM", "reason_id": "r1", "reason_code_name": "Membership"}],
		"related_nodes": {
			"cause": {"id": "24041", "name": "Administrators", "fullname": null, "asset_id": null, "labels": ["Local", "Group"], "sources": ["T.IO"],
				"isCrownJewel": false, "rbac_restricted": false, "vulnerability_id": null},
			"sources": [{"id": "9350", "name": "user01", "labels": ["Asset"], "sources": ["T.IO"], "isCrownJewel": false, "rbac_restricted": true}],
			"targets": [{"id": "7775", "name": "host01", "fullname": "host01.example.com", "asset_id": "a2", "labels": ["Asset"], "sources": [],
				"isCrownJewel": true, "rbac_restricted": false, "vulnerability_id": "CVE-2013-3900"}]}}
		""";

	internal static EquivalencyOptions<T> WithoutJsonElements<T>(EquivalencyOptions<T> options)
		=> options.Excluding(m => m.Type == typeof(JsonElement?) || m.Type == typeof(IReadOnlyList<JsonElement>));

	internal static DateTimeOffset Epoch(long seconds) => DateTimeOffset.FromUnixTimeSeconds(seconds);

	internal static AttackGraphNode ExpectedNode() => new()
	{
		Name = "host01",
		Description = "A Windows host",
		BuiltIn = false,
		WhenCreated = Epoch(1780792345),
		Acr = 7.5,
		Aes = 812,
		Avr = 6.1,
		ApaAes = 790,
		AssetId = "a1b2c3d4-0000-4000-8000-000000000002",
		LastScanned = Epoch(1782649050),
		LastObserved = Epoch(1782649051),
		LastLicensed = Epoch(1782649052),
		Sensors = ["NESSUS"],
		Sources =
		[
			new AttackGraphNodeSource
			{
				Name = "host01",
				FullName = "host01.example.com",
				Id = "3854",
				Labels = ["Asset"],
				IsCrownJewel = true,
				VulnerabilityId = "CVE-2013-3900",
				AssetId = "a1b2c3d4-0000-4000-8000-000000000002"
			}
		]
	};

	internal static AttackPathVector ExpectedVector() => new()
	{
		VectorId = "F5DF0174D274CDB976CF6B83B9725829",
		Name = "Attacker gains access to a Domain Administrator account",
		Summary = "An attacker escalates privileges.",
		IsNew = true,
		Priority = 10,
		PathStatus = "to_do",
		FirstAes = 812,
		LastAcr = 10,
		FindingsNames = ["SMB Signing not required"],
		Path = new AttackGraphPath
		{
			Start = ExpectedNode(),
			End = ExpectedNode(),
			Segments = [new AttackGraphSegment { Start = ExpectedNode(), End = ExpectedNode(), Relationship = new AttackGraphRelationship { Id = 77, Start = 4759, End = 3854, Type = "AdminTo" } }]
		},
		Techniques =
		[
			new AttackPathTechnique
			{
				Id = 12850,
				Name = "Windows Management Instrumentation",
				FullName = "WMI",
				Technique = "T1047",
				ExternalId = "T1047",
				Target = "host01",
				AssetId = "",
				ProcedureUuid = "a1b2c3d4-0000-4000-8000-000000000003",
				ApaWeight = 0.5,
				SourceInformation = "NESSUS",
				Labels = ["Procedure"],
				Nodes = [4759, 3854],
				WeaknessIds = ["CVE-2013-3900"],
				Method = new AttackProcedure
				{
					Id = 12850,
					Uuid = "b1",
					Name = "WMI execution",
					Status = "to_do",
					State = "open",
					VectorCount = 4,
					PriorityScore = 7.5,
					SourceInformation = "NESSUS",
					Updated = Epoch(1782649050)
				}
			}
		],
		Nodes = [new AttackPathNode { Id = 4759, Name = "user01", FullName = "EXAMPLE\\user01", AssetId = "a1b2c3d4-0000-4000-8000-000000000001", Labels = ["Asset", "ServiceAccount"] }],
		GraphNode = new AttackVectorGraphNode
		{
			Id = 14935,
			Labels = ["Vector"],
			Created = Epoch(1780792345),
			Changed = Epoch(1782649050),
			Actual = Epoch(1789475343),
			Type = "Vector",
			DisplayType = "Vector",
			Name = "Path",
			FullName = "F5DF0174D274CDB976CF6B83B9725829",
			Summary = "Escalation",
			VectorId = "F5DF0174D274CDB976CF6B83B9725829",
			AssetIds = "a1,a2",
			PathStatus = "to_do",
			Priority = 10,
			IsCrownJewel = true,
			HasMitigation = false,
			Providers = ["NESSUS"],
			RelatedNodes = ["{\"name\":\"user01\"}"]
		}
	};

	internal static AttackTechnique ExpectedTechnique() => new()
	{
		SerialId = 24041,
		MitreId = "T1021.001",
		Name = "Remote Desktop Protocol",
		TechniqueName = "Remote Desktop Protocol-24041",
		Priority = "high",
		State = "open",
		Status = "to_do",
		Created = new DateTimeOffset(2025, 4, 15, 20, 32, 54, TimeSpan.Zero),
		LastUpdatedAt = new DateTimeOffset(2026, 2, 10, 12, 48, 31, 387, TimeSpan.Zero),
		VectorCount = 43,
		TotalVectorCount = 95,
		CriticalAssetsCount = 22,
		TotalCriticalAssetsCount = 23,
		Tactics = ["Lateral Movement"],
		Tools = ["Empire"],
		Malwares = ["Ryuk"],
		Mitigations = ["M1035"],
		Groups = ["Wizard Spider"],
		AssetIds = ["a1"],
		DetectionIds = ["NESSUS:71246"],
		WeaknessIds = ["CVE-2013-3900"],
		SourceInformation = [ExpectedTechniqueSource()],
		RelatedNodes = ExpectedRelatedNodes()
	};

	internal static AttackTechniqueSource ExpectedTechniqueSource() => new()
	{
		Id = "nessus:71246",
		Type = "nessus plugin",
		AssetId = "a1",
		ProviderCode = "NESSUS",
		ProviderDetectionId = "71246",
		PluginName = "Enumerate Local Group Memberships",
		DetectionCode = "ELGM",
		ReasonId = "r1",
		ReasonCodeName = "Membership"
	};

	internal static AttackTechniqueRelatedNodes ExpectedRelatedNodes() => new()
	{
		Cause = new AttackTechniqueNode { Id = "24041", Name = "Administrators", Labels = ["Local", "Group"], Sources = ["T.IO"], IsCrownJewel = false, RbacRestricted = false },
		Sources = [new AttackTechniqueNode { Id = "9350", Name = "user01", Labels = ["Asset"], Sources = ["T.IO"], IsCrownJewel = false, RbacRestricted = true }],
		Targets =
		[
			new AttackTechniqueNode
			{
				Id = "7775",
				Name = "host01",
				FullName = "host01.example.com",
				AssetId = "a2",
				Labels = ["Asset"],
				IsCrownJewel = true,
				RbacRestricted = false,
				VulnerabilityId = "CVE-2013-3900"
			}
		]
	};
}
