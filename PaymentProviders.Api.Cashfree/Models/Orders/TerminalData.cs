using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Terminal Data in the create order response.</summary>
public class TerminalData
{
    [JsonProperty("agent_mobile_number")]
    public string? AgentMobileNumber { get; set; }

    [JsonProperty("cf_terminal_id")]
    public long? CfTerminalId { get; set; }

    [JsonProperty("merchant_terminal_id")]
    public string? MerchantTerminalId { get; set; }

    [JsonProperty("terminal_type")]
    public string? TerminalType { get; set; }
}
