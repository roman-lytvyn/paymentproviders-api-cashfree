namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Specifies the reason for settlement failure. The default value is used if this is not provided. This is required only if the status is FAILED.</summary>
public static class SimulateSettlementRequestErrorReason
{
    public const string DueToSomeTechnicalIssuesYourAmountWillBeSettledInTheNextSettlementCycle = "\"Due to some technical issues, your amount will be settled in the next settlement cycle.\"";

    public const string BankAccountDetailsYouHaveProvidedIsNotActiveWriteToCareCashfreeComWithTheUpdatedAccountDetails = "\"Bank account details you have provided is not active, write to care@cashfree.com with the updated account details.\"";

    public const string DueToSomeTechnicalIssuesAtTheBankYourAmountWillBeSettledInTheNextSettlementCycle = "\"Due to some technical issues at the bank, your amount will be settled in the next settlement cycle.\"";

    public const string BeneficiaryNameYouHaveProvidedIsIncorrectWriteToCareCashfreeComWithTheUpdatedDetails = "\"Beneficiary name you have provided is incorrect, write to care@cashfree.com with the updated details.\"";

    public const string UnableToSettleAmountToThisBeneficiaryAccountWriteToCareCashfreeComWithTheUpdatedAccountDetails = "\"Unable to settle amount to this beneficiary account, write to care@cashfree.com with the updated account details.\"";

    public const string BankAccountDetailsYouHaveProvidedAreInvalidWriteToCareCashfreeComWithTheUpdatedAccountDetails = "\"Bank account details you have provided are invalid, write to care@cashfree.com with the updated account details.\"";

    public const string TheIfscYouHaveProvidedForTheBankAccountIsInvalidWriteToCareCashfreeComWithTheValidIfsc = "\"The IFSC you have provided for the bank account is invalid, write to care@cashfree.com with the valid IFSC.\"";
}
