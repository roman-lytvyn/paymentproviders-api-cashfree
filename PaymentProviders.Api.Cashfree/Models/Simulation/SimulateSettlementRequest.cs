using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Object to simulate a settlement request.</summary>
public class SimulateSettlementRequest
{
    /// <summary>A list of orders for which you want to simulate settlement.</summary>
    [JsonProperty("merchant_order_ids")]
    public List<string>? MerchantOrderIds { get; set; }

    /// <summary>The start time (YYYY-MM-DD HH:mm:ss) from which transactions are picked for simulating settlement. You can pass a <c>txnTime</c> value for up to the last seven days.</summary>
    [JsonProperty("txn_time")]
    public string? TxnTime { get; set; }

    /// <summary>The simulation status. Possible values are SUCCESS, FAILED or PENDING.</summary>
    /// <seealso cref="SimulateSettlementRequestStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>Specifies the reason for settlement failure. The default value is used if this is not provided. This is required only if the status is FAILED.</summary>
    /// <seealso cref="SimulateSettlementRequestErrorReason"/>
    [JsonProperty("error_reason")]
    public string? ErrorReason { get; set; }
}
