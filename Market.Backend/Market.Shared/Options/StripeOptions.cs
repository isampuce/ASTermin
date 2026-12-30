namespace Market.Shared.Options;

/// <summary>
/// "Stripe" section. The key is a secret, so it is in user secrets and never in appsettings.json.
/// </summary>
public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    public string SecretKey { get; init; } = string.Empty;
}