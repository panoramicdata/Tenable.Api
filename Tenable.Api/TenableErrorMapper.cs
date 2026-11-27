using System.Text.Json;

namespace Tenable.Api;

/// <summary>
/// Turns a non-success response into a <see cref="TenableApiException"/>. Tenable documents no error format, so
/// the message is read tolerantly: from a JSON object's <c>message</c>, <c>error</c>, <c>detail</c>, <c>reason</c> or
/// <c>error_message</c> (a string, or an object holding one of those), else from a plain-text body, else a fallback naming
/// the status. HTML error pages are not used as messages.
/// </summary>
internal static class TenableErrorMapper
{
	/// <summary>The longest plain-text body used as a message.</summary>
	internal const int MaxTextLength = 500;

	private static readonly string[] MessageProperties = ["message", "error", "detail", "reason", "error_message"];

	public static async Task<Exception?> CreateAsync(HttpResponseMessage response)
	{
		if (response.IsSuccessStatusCode)
		{
			return null;
		}

		var body = await ReadBodyAsync(response).ConfigureAwait(false);
		var text = ParseMessage(body)
			?? $"HTTP {(int)response.StatusCode} ({response.ReasonPhrase ?? response.StatusCode.ToString()})";
		return new TenableApiException(response.StatusCode, text, RetryAfter(response));
	}

	/// <summary>The error text in <paramref name="body"/>, or <see langword="null"/> when it holds none.</summary>
	internal static string? ParseMessage(string body)
	{
		var trimmed = body.Trim();
		if (trimmed.Length == 0 || trimmed.StartsWith('<'))
		{
			return null;
		}

		if (trimmed.StartsWith('{') || trimmed.StartsWith('['))
		{
			return ParseJson(trimmed) is { } message ? Truncate(message) : null;
		}

		return Truncate(trimmed);
	}

	// A JSON message is capped as plain text is: some APIs put a stack trace or the whole request in it.
	private static string Truncate(string text) => text.Length > MaxTextLength ? text[..MaxTextLength] + "..." : text;

	private static string? ParseJson(string body)
	{
		try
		{
			using var document = JsonDocument.Parse(body);
			return FindMessage(document.RootElement, 0);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static string? FindMessage(JsonElement element, int depth)
	{
		if (element.ValueKind != JsonValueKind.Object)
		{
			return null;
		}

		foreach (var name in MessageProperties)
		{
			// One level down: {"error": {"message": "..."}}.
			if (element.TryGetProperty(name, out var property)
				&& (Text(property) ?? (depth == 0 ? FindMessage(property, 1) : null)) is { } found)
			{
				return found;
			}
		}

		return depth == 0 ? null : TitleOrDetail(element);
	}

	/// <summary>
	/// Within an error object, Identity Exposure's <c>{"error": {"title": "...", "details": [{"message": "..."}]}}</c>: the
	/// title, else the first detail's message.
	/// </summary>
	private static string? TitleOrDetail(JsonElement error)
		=> (error.TryGetProperty("title", out var title) ? Text(title) : null)
			?? (error.TryGetProperty("details", out var details) && details.ValueKind == JsonValueKind.Array
				? details.EnumerateArray().Select(DetailMessage).FirstOrDefault(m => m is not null)
				: null);

	private static string? DetailMessage(JsonElement detail)
		=> detail.ValueKind == JsonValueKind.Object && detail.TryGetProperty("message", out var message) ? Text(message) : null;

	/// <summary>The trimmed text of a JSON string, or <see langword="null"/> when it is not a string or is blank.</summary>
	private static string? Text(JsonElement value)
		=> value.ValueKind == JsonValueKind.String && value.GetString()!.Trim() is { Length: > 0 } text ? text : null;

	/// <summary>The wait the response asks for: a <c>Retry-After</c> delta, or the time until its date (never negative).</summary>
	internal static TimeSpan? RetryAfter(HttpResponseMessage response)
	{
		var header = response.Headers.RetryAfter;
		if (header?.Delta is { } delta)
		{
			return delta;
		}

		if (header?.Date is { } date)
		{
			var wait = date - DateTimeOffset.UtcNow;
			return wait > TimeSpan.Zero ? wait : TimeSpan.Zero;
		}

		return null;
	}

	private static async Task<string> ReadBodyAsync(HttpResponseMessage response)
	{
		try
		{
			return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is InvalidOperationException or HttpRequestException or IOException)
		{
			// An unsupported charset in Content-Type, or a connection lost while reading: report the status, not the read.
			return string.Empty;
		}
	}
}
