using Refit;
using System.Reflection;
using System.Text.Json.Serialization;
using Tenable.Api.Models;
using static Tenable.Api.Test.Support.Offenders;

namespace Tenable.Api.Test.Core;

public partial class ApiSurfaceTests
{
	/// <summary>
	/// Every public class in a <c>Models</c> namespace (any segment, so Platform's <c>Platform.Models.&lt;Category&gt;</c>
	/// counts), except <see cref="TenableFile"/>, a multipart part rather than a JSON model.
	/// </summary>
	private static readonly List<Type> ModelTypes =
		[.. ExportedTypes.Where(t => t.IsClass && t.Namespace!.Split('.').Contains("Models") && t != typeof(TenableFile))];

	/// <summary>The form request types: every <c>[Body(BodySerializationMethod.UrlEncoded)]</c> parameter.</summary>
	private static readonly List<Type> FormTypes = ParameterTypes(p => p.GetCustomAttribute<BodyAttribute>() is { SerializationMethod: BodySerializationMethod.UrlEncoded });

	/// <summary>The query option types: every <c>[Query]</c> parameter that is a class other than string.</summary>
	private static readonly List<Type> QueryTypes = ParameterTypes(p => p.GetCustomAttribute<QueryAttribute>() is not null && p.ParameterType.IsClass && p.ParameterType != typeof(string));

	private static List<Type> ParameterTypes(Func<ParameterInfo, bool> predicate)
		=> [.. Operations.SelectMany(o => o.Method.GetParameters()).Where(predicate).Select(p => p.ParameterType).Distinct()];

	private static PropertyInfo[] DeclaredProperties(Type type)
		=> type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

	private static bool Has<TAttribute>(PropertyInfo property) where TAttribute : Attribute => property.GetCustomAttribute<TAttribute>() is not null;

	private static bool IsIgnored(PropertyInfo property) => Has<JsonIgnoreAttribute>(property) || Has<JsonExtensionDataAttribute>(property);

	[Fact]
	public void TheAssembly_HasModelsToCheck()
	{
		ModelTypes.Should().NotBeEmpty();
		FormTypes.Should().NotBeEmpty("ASM's tag forms are form requests");
		QueryTypes.Should().NotBeEmpty("ASM's alert list options are query options");
	}

	[Fact]
	public void ModelProperties_NameTheirWireField()
		=> AssertNone(
			ModelTypes.SelectMany(t => DeclaredProperties(t)
				.Where(p => !Has<JsonPropertyNameAttribute>(p) && !Has<AliasAsAttribute>(p) && !IsIgnored(p))
				.Select(p => $"{t.FullName}.{p.Name}")),
			"every model property carries [JsonPropertyName] (or [AliasAs] on query options)");

	[Fact]
	public void FormRequestProperties_CarryBothNames()
		=> AssertNone(
			FormTypes.SelectMany(t => DeclaredProperties(t)
				.Where(p => !IsIgnored(p) && (!Has<JsonPropertyNameAttribute>(p) || !Has<AliasAsAttribute>(p)))
				.Select(p => $"{t.FullName}.{p.Name}")),
			"a form request property carries [AliasAs] (the form field) and [JsonPropertyName] (the same wire name)");

	[Fact]
	public void QueryOptionProperties_CarryAliasAs()
		=> AssertNone(
			QueryTypes.SelectMany(t => DeclaredProperties(t)
				.Where(p => !Has<AliasAsAttribute>(p))
				.Select(p => $"{t.FullName}.{p.Name}")),
			"a query option property carries [AliasAs(\"wire_name\")], or Refit would send its C# name");
}
