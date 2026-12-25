using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Allowed payment modes for this order. credit_card, debit_card, netbanking, paylater, etc are the values that can be passed to this parameter.</summary>
public class OrderMetaPaymentMethodsFiltersMethods
{
    /// <summary>It accepts value of "ALLOW" and allows only those modes present in it's neighbouring parameter "values.".</summary>
    [JsonProperty("action")]
    public string? Action { get; set; }

    /// <summary>The accepted entries for this paramter are "debit_card, credit_card, prepaid_card, upi, wallet, netbanking, banktransfer, paylater, paypal, debit_card_emi, credit_card_emi, upi_credit_card, upi_ppi, cardless_emi, account_based_payment, corporate_credit_card, sbc_debit_card, sbc_emandate, sbc_upi, sbc_credit_card.".</summary>
    [JsonProperty("values")]
    public List<string>? Values { get; set; }
}
