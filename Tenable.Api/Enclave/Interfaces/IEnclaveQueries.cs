using Refit;
using Tenable.Api.Enclave.Models;

namespace Tenable.Api.Enclave.Interfaces;

/// <summary>
/// The Container Security query language: the grids searches can query, and what each can be filtered on
/// (<c>public/consec/api/v1/query</c>).
/// </summary>
public interface IEnclaveQueries
{
	/// <summary>
	/// Lists the query types (<c>GET public/consec/api/v1/query/types</c>). Requires the <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The types.</returns>
	[Get("public/consec/api/v1/query/types")]
	Task<QueryTypeList> ListTypesAsync(CancellationToken cancellationToken);

	/// <summary>
	/// Gets a query type's properties and operators (<c>GET public/consec/api/v1/query/types/{typeName}</c>). Requires the
	/// <c>permConSecViewApp</c> permission.
	/// </summary>
	/// <param name="typeName">The type name, from <see cref="ListTypesAsync"/>.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The type's properties, operators and aliases.</returns>
	[Get("public/consec/api/v1/query/types/{typeName}")]
	Task<QueryTypeDefinition> GetTypeAsync(string typeName, CancellationToken cancellationToken);
}
