using Refit;
using Tenable.Api.Asm.Models;

namespace Tenable.Api.Asm.Interfaces;

/// <summary>ASM settings that apply to every inventory (<c>columns</c>).</summary>
public interface IAsmGlobal
{
	/// <summary>Lists the asset properties that can be filtered, sorted and exported by (<c>GET columns</c>).</summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The property names.</returns>
	[Get("columns")]
	Task<AssetColumns> GetColumnsAsync(CancellationToken cancellationToken);
}
