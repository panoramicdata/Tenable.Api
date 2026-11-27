using Tenable.Api.Asm.Models;

namespace Tenable.Api.Test.Asm;

public class AsmGlobalTests
{
	[Fact]
	public async Task GetColumns_ReadsColumns()
	{
		const string Response = """{"columns": ["bd.original_hostname", "bd.ip_address"]}""";
		var call = await TestClient.CaptureAsync<TenableAsmClient>((c, ct) => c.Global.GetColumnsAsync(ct), Response);
		call.ShouldBe(HttpMethod.Get, "/api/1.0/columns");

		var columns = await ReadWhenReadOnlyAsync<TenableAsmClient, AssetColumns>((c, ct) => c.Global.GetColumnsAsync(ct), Response);
		columns.Columns.Should().Equal("bd.original_hostname", "bd.ip_address");
	}
}
