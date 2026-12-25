using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class ScheduleOption
{
    [JsonProperty("settlement_schedule_message")]
    public string? SettlementScheduleMessage { get; set; }

    [JsonProperty("schedule_id")]
    public decimal? ScheduleId { get; set; }

    [JsonProperty("merchant_default")]
    public bool? MerchantDefault { get; set; }
}
