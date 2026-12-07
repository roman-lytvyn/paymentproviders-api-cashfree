using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OfferValidationsResponsePaymentMethod
{
    /// <summary>All offers applicable.</summary>
    [JsonProperty("all")]
    public Dictionary<string, dynamic>? All { get; set; }

    [JsonProperty("card")]
    public CardOffer? Card { get; set; }

    [JsonProperty("netbanking")]
    public OfferNBNetbanking? Netbanking { get; set; }

    [JsonProperty("app")]
    public WalletOffer? App { get; set; }

    [JsonProperty("upi")]
    public Dictionary<string, dynamic>? Upi { get; set; }

    [JsonProperty("paylater")]
    public PaylaterOffer? Paylater { get; set; }

    [JsonProperty("emi")]
    public EMIOffer? Emi { get; set; }
}
