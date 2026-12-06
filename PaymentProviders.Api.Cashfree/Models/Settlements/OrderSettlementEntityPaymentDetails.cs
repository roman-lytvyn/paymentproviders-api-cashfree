using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

public class OrderSettlementEntityPaymentDetails
{
    /// <summary>Cashfree Payments unique ID to identify the payment.</summary>
    [JsonProperty("cf_payment_id")]
    public string? CfPaymentId { get; set; }

    /// <summary>Date and time when the transaction was completed.</summary>
    [JsonProperty("payment_time")]
    public string? PaymentTime { get; set; }

    /// <summary>Currency of the payment.</summary>
    [JsonProperty("payment_currency")]
    public string? PaymentCurrency { get; set; }

    /// <summary>Net amount of the transaction that was a part of this settlement.</summary>
    [JsonProperty("payment_amount")]
    public decimal? PaymentAmount { get; set; }

    /// <summary>PG service charges that were deducted in this settlement.</summary>
    [JsonProperty("pg_service_charge")]
    public decimal? PgServiceCharge { get; set; }

    /// <summary>PG service taxes that were deducted in this settlement.</summary>
    [JsonProperty("pg_service_tax")]
    public decimal? PgServiceTax { get; set; }

    /// <summary>Split service charges that were deducted in this settlement.</summary>
    [JsonProperty("split_service_charge")]
    public decimal? SplitServiceCharge { get; set; }

    /// <summary>Split service taxes that were deducted in this settlement.</summary>
    [JsonProperty("split_service_tax")]
    public decimal? SplitServiceTax { get; set; }

    /// <summary>Surcharge collected from the customer.</summary>
    [JsonProperty("surcharge")]
    public decimal? Surcharge { get; set; }

    /// <summary>Tax on surcharge. Upto 4 decimal points.</summary>
    [JsonProperty("tax_on_surcharge")]
    public decimal? TaxOnSurcharge { get; set; }

    /// <summary>Currency in which service charges are applied.</summary>
    [JsonProperty("charges_currency")]
    public string? ChargesCurrency { get; set; }

    /// <summary>Forex conversion handling charge.</summary>
    [JsonProperty("forex_conversion_handling_charge")]
    public decimal? ForexConversionHandlingCharge { get; set; }

    /// <summary>Forex conversion handling tax.</summary>
    [JsonProperty("forex_conversion_handling_tax")]
    public decimal? ForexConversionHandlingTax { get; set; }

    /// <summary>Forex conversion rate applied.</summary>
    [JsonProperty("forex_conversion_rate")]
    public decimal? ForexConversionRate { get; set; }

    /// <summary>Vendor commission/split that was deducted in this settlement.</summary>
    [JsonProperty("vendor_commission")]
    public decimal? VendorCommission { get; set; }

    /// <summary>Amount after deducting all charges.</summary>
    [JsonProperty("settlement_amount")]
    public decimal? SettlementAmount { get; set; }

    /// <summary>Indicates how Cashfree's service charges are applied for this payment.</summary>
    /// <seealso cref="OrderSettlementEntityPaymentDetailsChargeType"/>
    [JsonProperty("charge_type")]
    public string? ChargeType { get; set; }

    /// <summary>Indicates who bears Cashfree's service charges.</summary>
    /// <seealso cref="OrderSettlementEntityPaymentDetailsChargedTo"/>
    [JsonProperty("charged_to")]
    public string? ChargedTo { get; set; }
}
