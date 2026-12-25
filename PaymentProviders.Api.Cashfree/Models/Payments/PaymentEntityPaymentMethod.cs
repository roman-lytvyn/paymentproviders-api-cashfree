using System.Collections.Generic;
using Newtonsoft.Json;
using PaymentProviders.Api.Cashfree.Transport;

namespace PaymentProviders.Api.Cashfree.Models;

public class PaymentEntityPaymentMethod
{
    [JsonProperty("card")]
    public PaymentMethodCardInPaymentsEntityCard? Card { get; set; }

    [JsonProperty("netbanking")]
    public PaymentMethodNetBankingInPaymentsEntityNetbanking? Netbanking { get; set; }

    [JsonProperty("upi")]
    public PaymentMethodUPIInPaymentsEntityUpi? Upi { get; set; }

    [JsonProperty("app")]
    public PaymentMethodAppInPaymentsEntityApp? App { get; set; }

    [JsonProperty("cardless_emi")]
    public PaymentMethodAppInPaymentsEntityApp? CardlessEmi { get; set; }

    [JsonProperty("paylater")]
    public PaymentMethodAppInPaymentsEntityApp? Paylater { get; set; }

    [JsonProperty("emi")]
    public PaymentMethodCardEMIInPaymentsEntityEmi? Emi { get; set; }

    [JsonProperty("banktransfer")]
    public PaymentMethodBankTransferInPaymentsEntityBanktransfer? Banktransfer { get; set; }

    [JsonProperty("others")]
    [JsonConverter(typeof(FreeFormMapConverter))]
    public Dictionary<string, string>? Others { get; set; }
}
