namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>Card bank name, required for EMI payments. This is the bank user has selected for EMI. One of ["hdfc, "kotak", "icici", "rbl", "bob", "standard chartered", "axis", "au", "yes", "sbi", "fed", "hsbc", "citi", "amex"].</summary>
public static class CardEMICardBankName
{
    public const string Hdfc = "hdfc";

    public const string Kotak = "kotak";

    public const string Icici = "icici";

    public const string Rbl = "rbl";

    public const string Bob = "bob";

    public const string StandardChartered = "standard chartered";

    public const string Axis = "axis";

    public const string Au = "au";

    public const string Yes = "yes";

    public const string Sbi = "sbi";

    public const string Fed = "fed";

    public const string Hsbc = "hsbc";

    public const string Citi = "citi";

    public const string Amex = "amex";
}
