using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class EvidencesToContestDispute
{
    [JsonProperty("document_type")]
    public string? DocumentType { get; set; }

    [JsonProperty("document_description")]
    public string? DocumentDescription { get; set; }
}
