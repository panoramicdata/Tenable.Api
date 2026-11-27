using System.Net;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Test.Support;

/// <summary>The request and response checks the AWS, Azure and Cloudflare key tests share.</summary>
internal static class AsmKeysTestKit
{
	private const string SuccessJson = """{"success": true}""";

	/// <summary>Asserts that <paramref name="list"/> sends <c>GET</c> to <paramref name="path"/> and reads the keys.</summary>
	public static async Task KeyListShouldReadKeysAsync(Func<TenableAsmClient, CancellationToken, Task<IReadOnlyList<CloudKey>>> list, string path)
	{
		const string Response = """[{"id": 3, "name": "Production"}, {"id": 4, "name": null}]""";
		var call = await TestClient.CaptureAsync(list, Response);
		RecordedCallAssertions.ShouldBe(call, HttpMethod.Get, path);

		var keys = await SideEffectTestKit.ReadWhenReadOnlyAsync(list, Response);
		keys.Should().BeEquivalentTo([new CloudKey { Id = 3, Name = "Production" }, new CloudKey { Id = 4 }]);
	}

	/// <summary>Asserts that <paramref name="create"/> posts <paramref name="body"/> to <paramref name="path"/> and reads the new key.</summary>
	public static async Task KeyCreateShouldPostAsync(Func<TenableAsmClient, CancellationToken, Task<CloudKeyCreated>> create, string path, string body)
	{
		const string Response = """{"id": 12, "aws_user_arn": "arn:aws:iam::123456789012:user/asm", "external_id": "ext-1"}""";
		var call = await TestClient.CaptureAsync(create, Response);
		RecordedCallAssertions.ShouldBe(call, HttpMethod.Post, path, body: body);

		var created = await TestClient.ReadAsync(create, Response);
		created.Should().BeEquivalentTo(new CloudKeyCreated { Id = 12, AwsUserArn = "arn:aws:iam::123456789012:user/asm", ExternalId = "ext-1" });
		await SideEffectTestKit.ShouldBeRefusedWhenReadOnlyAsync(create, "POST", path.Replace("/api/1.0/", "", StringComparison.Ordinal));
	}

	/// <summary>Asserts that <paramref name="update"/> posts the new name of key 3 to <paramref name="path"/>.</summary>
	public static async Task KeyUpdateShouldPostNameAsync(Func<TenableAsmClient, CloudKeyRenameRequest, CancellationToken, Task<SuccessResult>> update, string path)
	{
		var request = new CloudKeyRenameRequest { Name = "Staging" };
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => update(c, request, ct), SuccessJson);
		RecordedCallAssertions.ShouldBe(call, HttpMethod.Post, path, body: """{"name":"Staging"}""");

		var result = await TestClient.ReadAsync<TenableAsmClient, SuccessResult>((c, ct) => update(c, request, ct), SuccessJson);
		result.Success.Should().BeTrue();
		await SideEffectTestKit.ShouldBeRefusedWhenReadOnlyAsync<TenableAsmClient>((c, ct) => update(c, request, ct), "POST", path.Replace("/api/1.0/", "", StringComparison.Ordinal));
	}

	/// <summary>Asserts that <paramref name="delete"/> sends <c>DELETE</c> to <paramref name="path"/>.</summary>
	public static async Task KeyDeleteShouldSendDeleteAsync(Func<TenableAsmClient, CancellationToken, Task<SuccessResult>> delete, string path)
	{
		var call = await TestClient.CaptureAsync(delete, SuccessJson);
		RecordedCallAssertions.ShouldBe(call, HttpMethod.Delete, path);

		var result = await TestClient.ReadAsync(delete, """{"success": false}""");
		result.Success.Should().BeFalse();
		await SideEffectTestKit.ShouldBeRefusedWhenReadOnlyAsync(delete, "DELETE", path.Replace("/api/1.0/", "", StringComparison.Ordinal));
	}

	/// <summary>Asserts that <paramref name="call"/> maps a 404 with the ASM error body.</summary>
	public static Task KeyNotFoundShouldFailAsync(Func<TenableAsmClient, CancellationToken, Task> call)
		=> TestClient.ShouldFailAsync(call, HttpStatusCode.NotFound, """{"code": "NOT_FOUND", "message": "Key not found"}""", "Key not found");
}
