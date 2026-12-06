namespace PaymentProviders.Api.Cashfree.Models;

/// <summary>One of ["Kotak", "ICICI", "RBL", "BOB", "Standard Chartered"]. Card bank name, required for EMI payments. This is the bank user has selected for EMI.</summary>
public static class CardCardBankName
{
    public const string Kotak = "Kotak";

    public const string Icici = "ICICI";

    public const string Rbl = "RBL";

    public const string Bob = "BOB";

    public const string StandardChartered = "Standard Chartered";
}
