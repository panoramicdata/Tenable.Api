using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Tenable.Api.Test.Support;

/// <summary>
/// Shared helpers for the Identity Exposure tests: requests through a <see cref="TenableIdentityExposureClient"/>, and a
/// mapping check that every modelled field of a response type is in the test JSON and survives a read and a write.
/// </summary>
internal static class IdentityExposureTestKit
{
	private const string ModelsNamespace = "Tenable.Api.IdentityExposure.Models";

	/// <summary>Runs <paramref name="call"/> against <paramref name="response"/> and returns the one request it sent.</summary>
	public static Task<RecordedCall> CaptureIeAsync(Func<TenableIdentityExposureClient, CancellationToken, Task> call, string response = "{}")
		=> TestClient.CaptureAsync(call, response);

	/// <summary>
	/// Reads <paramref name="json"/> through <paramref name="call"/>, then asserts that every property of the result type
	/// (and of the models it holds) appears in <paramref name="json"/> with a value, and that writing the result back gives
	/// the same JSON. Paths in <paramref name="absent"/> (such as <c>$[].attributes[].valueType</c>) may be missing.
	/// </summary>
	public static async Task<T> ReadMappedAsync<T>(Func<TenableIdentityExposureClient, CancellationToken, Task<T>> call, string json, params string[] absent)
	{
		var result = await TestClient.ReadAsync(call, json);
		var expected = JsonNode.Parse(json);
		var missing = new List<string>();
		CollectMissing(typeof(T), expected, "$", missing);
		missing.Except(absent).Should().BeEmpty("the test JSON must give every modelled field a value");

		var written = JsonSerializer.SerializeToNode(result, TenableJson.Options);
		JsonNode.DeepEquals(WithoutNulls(written), WithoutNulls(expected)).Should().BeTrue(
			"every field must survive a read and a write; wrote {0}", written?.ToJsonString());
		return result;
	}

	/// <summary>Asserts that a read-only Identity Exposure client refuses <paramref name="call"/> with <paramref name="method"/> on <paramref name="path"/>.</summary>
	public static Task ShouldRefuseIeAsync(Func<TenableIdentityExposureClient, CancellationToken, Task> call, string method, string path)
		=> SideEffectTestKit.ShouldBeRefusedWhenReadOnlyAsync(call, method, path);

	/// <summary>Asserts that a read-only Identity Exposure client sends the read-only POST <paramref name="call"/>.</summary>
	public static Task<T> ReadWhenReadOnlyIeAsync<T>(Func<TenableIdentityExposureClient, CancellationToken, Task<T>> call, string response)
		=> SideEffectTestKit.ReadWhenReadOnlyAsync(call, response);

	/// <summary>Asserts that <paramref name="call"/> raises <see cref="TenableApiException"/> with Tenable's error message.</summary>
	public static Task ShouldFailIeAsync(Func<TenableIdentityExposureClient, CancellationToken, Task> call, System.Net.HttpStatusCode status, string message)
		=> TestClient.ShouldFailAsync(
			call,
			status,
			$$"""{"error": {"code": "ERROR", "title": "Error", "resource": "api", "details": []}, "message": "{{message}}"}""",
			message);

	private static void CollectMissing(Type type, JsonNode? node, string path, List<string> missing)
	{
		switch (node)
		{
			case JsonArray array when ListElementType(type) is { } element:
				foreach (var item in array)
				{
					CollectMissing(element, item, path + "[]", missing);
				}

				break;
			case JsonObject json when type.Namespace == ModelsNamespace && type.IsClass:
				CollectMissingProperties(type, json, path, missing);
				break;
			default:
				// A scalar, or an object or array the model keeps as JsonElement: nothing below it to check.
				break;
		}
	}

	private static void CollectMissingProperties(Type type, JsonObject json, string path, List<string> missing)
	{
		foreach (var property in type.GetProperties())
		{
			var name = property.GetCustomAttribute<JsonPropertyNameAttribute>()!.Name;
			if (json[name] is { } child)
			{
				CollectMissing(property.PropertyType, child, path + "." + name, missing);
			}
			else
			{
				missing.Add(path + "." + name);
			}
		}
	}

	private static Type? ListElementType(Type type)
		=> type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IReadOnlyList<>) ? type.GetGenericArguments()[0] : null;

	private static JsonNode? WithoutNulls(JsonNode? node)
	{
		if (node is JsonObject json)
		{
			foreach (var (name, _) in json.Where(p => p.Value is null).ToList())
			{
				json.Remove(name);
			}

			foreach (var (_, value) in json)
			{
				WithoutNulls(value);
			}
		}
		else if (node is JsonArray array)
		{
			foreach (var item in array)
			{
				WithoutNulls(item);
			}
		}

		return node;
	}
}
