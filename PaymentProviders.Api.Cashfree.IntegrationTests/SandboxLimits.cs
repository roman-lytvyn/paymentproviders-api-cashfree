namespace PaymentProviders.Api.Cashfree.IntegrationTests;

/// <summary>Endpoints no test can call successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	private const string Cards = "Card payments need a PCI-enabled merchant account and a live card network; the sandbox answers test cards with a hosted-page step only.";
	private const string Split = "Easy Split is a separately activated product of the merchant account.";
	private const string Disputes = "A dispute is raised by a cardholder's bank; the sandbox has none to read or accept.";
	private const string Saved = "Needs a card or UPI instrument the customer saved through a hosted checkout, which no API call can do.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["POST /orders/sessions/authorize"] = Cards,
		["POST /orders/pay/authenticate/{cfPaymentId}"] = "Takes the OTP of a card payment, see the card limit.",
		["POST /orders/{orderId}/authorization"] = "Captures or voids a pre-authorised payment, which needs a card.",
		["GET /disputes/{disputeId}"] = Disputes,
		["PUT /disputes/{disputeId}/accept"] = Disputes,
		["GET /orders/{orderId}/disputes"] = Disputes,
		["GET /payments/{cfPaymentId}/disputes"] = Disputes,
		["GET /customers/{customerId}/instruments"] = Saved,
		["GET /customers/{customerId}/instruments/{instrumentId}"] = Saved,
		["DELETE /customers/{customerId}/instruments/{instrumentId}"] = Saved,
		["GET /customers/{customerId}/instruments/{instrumentId}/cryptogram"] = Saved,
		["POST /eligibility/cardlessemi"] = "Needs the cardless EMI product to be enabled on the account.",
		["POST /eligibility/paylater"] = "Needs the pay later product to be enabled on the account.",
		["POST /utilities/pars"] = "Needs the PAR (network tokenisation) product to be enabled on the account.",
		["POST /easy-split/vendors"] = Split,
		["GET /easy-split/vendors/{vendorId}"] = Split,
		["PATCH /easy-split/vendors/{vendorId}"] = Split,
		["GET /easy-split/vendors/{vendorId}/balances"] = Split,
		["POST /easy-split/vendors/{vendorId}/adjustment"] = Split,
		["POST /easy-split/vendors/{vendorId}/transfer"] = Split,
		["GET /easy-split/vendor-docs/{vendorId}"] = Split,
		["GET /easy-split/vendor-docs/{vendorId}/download/{docType}"] = Split,
		["GET /easy-split/amount/{amount}/charges"] = Split,
		["POST /easy-split/orders/{orderId}/split"] = Split,
		["POST /easy-split/static-split"] = Split,
		["GET /easy-split/orders/{orderId}"] = Split,
		["POST /split/order/vendor/recon"] = Split,
		["POST /recon/vendor"] = Split,
		["POST /simulate/settlement"] = "Needs settlements to be enabled on the sandbox account.",
		["GET /simulate/settlement/{simulationId}"] = "Needs settlements to be enabled on the sandbox account.",
	};
}
