using System.Security.Cryptography;
using System.Text;

namespace AILogAnalyzerResearch.Services;

public static class SharedPasswordAuth
{
    public const string ResearcherRole = "Researcher";
    public const string ParticipantRole = "Participant";

    public static string? ResolveRole(string? submittedPassword, IConfiguration configuration) =>
        ResolveRole(
            submittedPassword,
            configuration["Auth:ResearcherPassword"],
            configuration["Auth:ParticipantPassword"]);

    public static string? ResolveRole(
        string? submittedPassword,
        string? researcherPassword,
        string? participantPassword)
    {
        if (string.IsNullOrEmpty(submittedPassword))
        {
            return null;
        }

        if (Matches(submittedPassword, researcherPassword))
        {
            return ResearcherRole;
        }

        if (Matches(submittedPassword, participantPassword))
        {
            return ParticipantRole;
        }

        return null;
    }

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
