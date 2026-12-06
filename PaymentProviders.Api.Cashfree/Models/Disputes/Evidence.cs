using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class Evidence
{
    [JsonProperty("document_id")]
    public long? DocumentId { get; set; }

    [JsonProperty("document_name")]
    public string? DocumentName { get; set; }

    [JsonProperty("document_type")]
    public string? DocumentType { get; set; }
}
