namespace Market.Application.Modules.Sales.Reservations.Common;

/// <summary>
/// Currencies in which the deposit can be paid.
/// </summary>
public static class PaymentCurrencies
{
    public const string Bam = "BAM";
    public const string Eur = "EUR";

    public static readonly string[] All = [Bam, Eur];
}