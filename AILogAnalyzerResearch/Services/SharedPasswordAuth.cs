using System.Security.Cryptography;
using System.Text;

namespace AILogAnalyzerResearch.Services;

public static class SharedPasswordAuth
{
    public const string ResearcherRole = "Researcher";
    public const string ParticipantRole = "Participant";

    public static bool IsResearcherPassword(string? submittedPassword, IConfiguration configuration) =>
        IsResearcherPassword(submittedPassword, configuration["Auth:ResearcherPassword"]);

    public static bool IsParticipantPassword(string? submittedPassword, IConfiguration configuration) =>
        IsParticipantPassword(submittedPassword, configuration["Auth:ParticipantPassword"]);

    public static bool IsResearcherPassword(string? submittedPassword, string? configuredPassword) =>
        !string.IsNullOrEmpty(submittedPassword) && Matches(submittedPassword, configuredPassword);

    public static bool IsParticipantPassword(string? submittedPassword, string? configuredPassword) =>
        !string.IsNullOrEmpty(submittedPassword) && Matches(submittedPassword, configuredPassword);

    public static string NormalizeLocalReturnUrl(string? returnUrl, string role)
    {
        if (!string.IsNullOrWhiteSpace(returnUrl) &&
            returnUrl.StartsWith('/') &&
            !returnUrl.StartsWith("//") &&
            !returnUrl.StartsWith("/\\"))
        {
            return returnUrl;
        }

        return role == ResearcherRole ? "/researcher" : "/participant";
    }

    private static bool Matches(string submitted, string? configured)
    {
        if (string.IsNullOrWhiteSpace(configured))
        {
            return false;
        }

        var submittedHash = SHA256.HashData(Encoding.UTF8.GetBytes(submitted));
        var configuredHash = SHA256.HashData(Encoding.UTF8.GetBytes(configured));
        return CryptographicOperations.FixedTimeEquals(submittedHash, configuredHash);
    }
}
