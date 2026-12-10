using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>Why a payment failed.</summary>
public class CashfreeWebhookError
{
	/// <summary>The error code.</summary>
	[JsonProperty("error_code")]
	public string? ErrorCode { get; set; }

	/// <summary>The description of the error.</summary>
	[JsonProperty("error_description")]
	public string? ErrorDescription { get; set; }

	/// <summary>The reason of the error.</summary>
	[JsonProperty("error_reason")]
	public string? ErrorReason { get; set; }

	/// <summary>Where the error came from.</summary>
	[JsonProperty("error_source")]
	public string? ErrorSource { get; set; }

	/// <summary>The error code of the bank or gateway.</summary>
	[JsonProperty("error_code_raw")]
	public string? ErrorCodeRaw { get; set; }

	/// <summary>The error description of the bank or gateway.</summary>
	[JsonProperty("error_description_raw")]
	public string? ErrorDescriptionRaw { get; set; }
}
