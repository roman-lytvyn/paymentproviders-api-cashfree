using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Filter for Payment Methods.</summary>
public class PaymentMethodsFilters
{
    /// <summary>Array of payment methods to be filtered. This is optional, by default all payment methods will be returned. Possible values in [ 'debit_card', 'credit_card', 'prepaid_card', 'corporate_credit_card', 'upi', 'wallet', 'netbanking', 'banktransfer', 'paylater', 'paypal', 'debit_card_emi', 'credit_card_emi', 'upi_credit_card', 'upi_ppi', 'cardless_emi', 'account_based_payment' ].</summary>
    [JsonProperty("payment_methods")]
    public List<string>? PaymentMethods { get; set; }
}
