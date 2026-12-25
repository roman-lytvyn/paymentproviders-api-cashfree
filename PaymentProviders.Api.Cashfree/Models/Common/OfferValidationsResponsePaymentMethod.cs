using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

public class OfferValidationsResponsePaymentMethod
{
    /// <summary>All offers applicable.</summary>
    [JsonProperty("all")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? All { get; set; }

    [JsonProperty("card")]
    public CardOffer? Card { get; set; }

    [JsonProperty("netbanking")]
    public OfferNBNetbanking? Netbanking { get; set; }

    [JsonProperty("app")]
    public WalletOffer? App { get; set; }

    [JsonProperty("upi")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Upi { get; set; }

    [JsonProperty("paylater")]
    public PaylaterOffer? Paylater { get; set; }

    [JsonProperty("emi")]
    public EMIOffer? Emi { get; set; }
}
