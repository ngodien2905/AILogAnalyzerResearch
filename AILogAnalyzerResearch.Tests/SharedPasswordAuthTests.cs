using AILogAnalyzerResearch.Services;

namespace AILogAnalyzerResearch.Tests;

public sealed class SharedPasswordAuthTests
{
    [Fact]
    public void ResolveRole_matches_configured_passwords_and_rejects_wrong_input()
    {
        Assert.Equal(
            SharedPasswordAuth.ResearcherRole,
            SharedPasswordAuth.ResolveRole("res-secret", "res-secret", "part-secret"));

        Assert.Equal(
            SharedPasswordAuth.ParticipantRole,
            SharedPasswordAuth.ResolveRole("part-secret", "res-secret", "part-secret"));

        Assert.Null(SharedPasswordAuth.ResolveRole("wrong", "res-secret", "part-secret"));
        Assert.Null(SharedPasswordAuth.ResolveRole("", "res-secret", "part-secret"));
    }

    [Fact]
    public void ResolveRole_treats_blank_configured_password_as_disabled()
    {
        Assert.Null(SharedPasswordAuth.ResolveRole("", "", "part-secret"));
        Assert.Null(SharedPasswordAuth.ResolveRole("   ", "   ", "   "));
        Assert.Equal(
            SharedPasswordAuth.ParticipantRole,
            SharedPasswordAuth.ResolveRole("part-secret", null, "part-secret"));
    }

    [Fact]
    public void NormalizeLocalReturnUrl_allows_only_local_paths()
    {
        Assert.Equal("/researcher/review", SharedPasswordAuth.NormalizeLocalReturnUrl("/researcher/review", SharedPasswordAuth.ResearcherRole));
        Assert.Equal("/researcher", SharedPasswordAuth.NormalizeLocalReturnUrl("https://example.com", SharedPasswordAuth.ResearcherRole));
        Assert.Equal("/participant", SharedPasswordAuth.NormalizeLocalReturnUrl("//example.com", SharedPasswordAuth.ParticipantRole));
    }
}
