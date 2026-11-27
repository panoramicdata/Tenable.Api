using Refit;
using Tenable.Api.ExposureManagement.Models;

namespace Tenable.Api.ExposureManagement.Interfaces;

/// <summary>
/// Exposure view cards (<c>api/v1/t1/exposure-view/cards/...</c>). In beta: the responses may change. Needs the Basic [16]
/// role or the <c>EXPOSURE_MANAGEMENT.ANALYTICS.EXPOSURE_VIEW.READ</c> privilege.
/// </summary>
public interface IExposureView
{
	/// <summary>Lists the exposure view cards (<c>GET api/v1/t1/exposure-view/cards</c>).</summary>
	/// <param name="options">Card type, name, order and paging; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>A page of cards.</returns>
	[Get("api/v1/t1/exposure-view/cards")]
	Task<ExposureCardList> ListCardsAsync([Query] ExposureCardListOptions? options, CancellationToken cancellationToken);

	/// <summary>
	/// Gets an exposure view card with its scores, trends and SLA details (<c>GET api/v1/t1/exposure-view/cards/{card_id}</c>).
	/// The trend and SLA data cover the last 30 days unless the options set other dates.
	/// </summary>
	/// <param name="cardId">The card ID.</param>
	/// <param name="options">Trend and SLA date ranges and filters; <see langword="null"/> for Tenable's defaults.</param>
	/// <param name="cancellationToken">A cancellation token.</param>
	/// <returns>The card.</returns>
	[Get("api/v1/t1/exposure-view/cards/{cardId}")]
	Task<ExposureCard> GetCardAsync(string cardId, [Query] ExposureCardOptions? options, CancellationToken cancellationToken);
}
