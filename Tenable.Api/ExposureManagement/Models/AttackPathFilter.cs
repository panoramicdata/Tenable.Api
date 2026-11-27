using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tenable.Api.ExposureManagement.Models;

/// <summary>
/// A filter of the attack path and attack technique searches and exports: either one condition (a property, an operator
/// and a value) or a group of conditions combined with a logical operator.
/// </summary>
/// <remarks>
/// <para>
/// Build one with <see cref="Condition"/> or <see cref="Group"/>. A condition's value is a string, a number, a boolean or
/// a list of strings or numbers; a group's value is its list of conditions, which may themselves be groups (up to two
/// levels deep).
/// </para>
/// <para>
/// The spelling of the operators differs between endpoints: the attack path search combines conditions with <c>AND</c> and
/// <c>OR</c>, the other searches and the exports with <c>and</c> and <c>or</c>, and each documents its own comparison
/// operators (such as <c>eq</c>, <c>neq</c>, <c>contains</c> or <c>includes</c>).
/// </para>
/// </remarks>
public sealed class AttackPathFilter
{
	/// <summary>The property a condition filters on, such as <c>priority</c>; <see langword="null"/> for a group (<c>property</c>).</summary>
	[JsonPropertyName("property")]
	public string? Property { get; init; }

	/// <summary>The comparison operator of a condition, or the logical operator of a group (<c>operator</c>).</summary>
	[JsonPropertyName("operator")]
	public string? Operator { get; init; }

	/// <summary>The value of a condition, or the conditions of a group (<c>value</c>).</summary>
	[JsonPropertyName("value")]
	public JsonElement? Value { get; init; }

	/// <summary>Creates one condition.</summary>
	/// <param name="property">The property, such as <c>priority</c>.</param>
	/// <param name="operator">The comparison operator, such as <c>eq</c>.</param>
	/// <param name="value">The value: a string, number or boolean, or a list of strings or numbers.</param>
	/// <returns>The condition.</returns>
	public static AttackPathFilter Condition(string property, string @operator, object value)
		=> new() { Property = property, Operator = @operator, Value = JsonSerializer.SerializeToElement(value, TenableJson.Options) };

	/// <summary>Creates a group of conditions.</summary>
	/// <param name="operator">The logical operator, such as <c>and</c> or <c>OR</c>.</param>
	/// <param name="conditions">The conditions or nested groups.</param>
	/// <returns>The group.</returns>
	public static AttackPathFilter Group(string @operator, params IReadOnlyList<AttackPathFilter> conditions)
		=> new() { Operator = @operator, Value = JsonSerializer.SerializeToElement(conditions, TenableJson.Options) };
}
