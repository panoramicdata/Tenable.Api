using Tenable.Api.Asm.Models;
using static Tenable.Api.Test.Support.AsmKeysTestKit;

namespace Tenable.Api.Test.Asm;

public class AsmAwsKeysTests
{
	[Fact]
	public Task List_ReadsKeys()
		=> KeyListShouldReadKeysAsync((c, ct) => c.AwsKeys.ListAsync(ct), "/api/1.0/business/aws-keys");

	[Fact]
	public Task Create_PostsAccessKeys()
		=> KeyCreateShouldPostAsync(
			(c, ct) => c.AwsKeys.CreateAsync(new AwsKeyCreateRequest { Name = "Prod", AccessKey = "fake-access", SecretKey = "fake-secret" }, ct),
			"/api/1.0/business/aws-keys",
			"""{"access_key":"fake-access","secret_key":"fake-secret","name":"Prod"}""");

	[Fact]
	public Task CreateKeyless_PostsRole()
		=> KeyCreateShouldPostAsync(
			(c, ct) => c.AwsKeys.CreateKeylessAsync(new AwsKeylessKeyCreateRequest { Name = "Prod", RoleArn = "arn:aws:iam::123456789012:role/asm" }, ct),
			"/api/1.0/business/aws-keys/keyless",
			"""{"role_arn":"arn:aws:iam::123456789012:role/asm","name":"Prod"}""");

	[Fact]
	public Task Update_PostsName()
		=> KeyUpdateShouldPostNameAsync((c, request, ct) => c.AwsKeys.UpdateAsync(3, request, ct), "/api/1.0/business/aws-keys/3");

	[Fact]
	public Task Delete_SendsDelete()
		=> KeyDeleteShouldSendDeleteAsync((c, ct) => c.AwsKeys.DeleteAsync(3, ct), "/api/1.0/business/aws-keys/3");

	[Fact]
	public Task NotFound_RaisesApiException()
		=> KeyNotFoundShouldFailAsync((c, ct) => c.AwsKeys.DeleteAsync(99, ct));
}
