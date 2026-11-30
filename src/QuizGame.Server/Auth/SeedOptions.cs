namespace QuizGame.Server.Auth;

/// Seed game master account (.env: Seed__AdminUsername / Seed__AdminPassword).
public sealed class SeedOptions
{
    public const string Section = "Seed";

    public string AdminUsername { get; set; } = "";

    /// Set via environment (Seed__AdminPassword). Never committed.
    public string AdminPassword { get; set; } = "";
}
