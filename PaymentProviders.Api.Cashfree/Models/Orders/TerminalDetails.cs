using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Use this if you are creating an order for cashfree's softPOS.</summary>
public class TerminalDetails
{
    /// <summary>date time at which terminal is added.</summary>
    [JsonProperty("added_on")]
    public string? AddedOn { get; set; }

    /// <summary>Cashfree terminal ID, this is a required parameter when you do not provide the terminal phone number.</summary>
    [JsonProperty("cf_terminal_id")]
    public long? CfTerminalId { get; set; }

    /// <summary>last instant when this terminal was updated.</summary>
    [JsonProperty("last_updated_on")]
    public string? LastUpdatedOn { get; set; }

    /// <summary>location of terminal.</summary>
    [JsonProperty("terminal_address")]
    public string? TerminalAddress { get; set; }

    /// <summary>terminal id for merchant reference.</summary>
    [JsonProperty("terminal_id")]
    public string? TerminalId { get; set; }

    /// <summary>name of terminal/agent/storefront.</summary>
    [JsonProperty("terminal_name")]
    public string? TerminalName { get; set; }

    /// <summary>note given by merchant while creating the terminal.</summary>
    [JsonProperty("terminal_note")]
    public string? TerminalNote { get; set; }

    /// <summary>mobile num of the terminal/agent/storefront,This is a required parameter when you do not provide the cf_terminal_id.</summary>
    [JsonProperty("terminal_phone_no")]
    public string? TerminalPhoneNo { get; set; }

    /// <summary>status of terminal active/inactive.</summary>
    [JsonProperty("terminal_status")]
    public string? TerminalStatus { get; set; }

    /// <summary>To identify the type of terminal product in use, in this case it is SPOS.</summary>
    [JsonProperty("terminal_type")]
    public string? TerminalType { get; set; }
}
