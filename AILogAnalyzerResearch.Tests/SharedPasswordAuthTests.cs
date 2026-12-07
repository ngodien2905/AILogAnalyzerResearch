using AILogAnalyzerResearch.Services;

namespace AILogAnalyzerResearch.Tests;

public sealed class SharedPasswordAuthTests
{
    [Fact]
    public void Researcher_password_matches_configured_value_and_rejects_wrong_input()
    {
        Assert.True(SharedPasswordAuth.IsResearcherPassword("res-secret", "res-secret"));
        Assert.False(SharedPasswordAuth.IsResearcherPassword("wrong", "res-secret"));
        Assert.False(SharedPasswordAuth.IsResearcherPassword("", "res-secret"));
        Assert.False(SharedPasswordAuth.IsResearcherPassword("res-secret", ""));
    }

    [Fact]
    public void Participant_password_matches_configured_value_and_rejects_wrong_input()
    {
        Assert.True(SharedPasswordAuth.IsParticipantPassword("participant-secret", "participant-secret"));
        Assert.False(SharedPasswordAuth.IsParticipantPassword("wrong", "participant-secret"));
        Assert.False(SharedPasswordAuth.IsParticipantPassword("", "participant-secret"));
        Assert.False(SharedPasswordAuth.IsParticipantPassword("participant-secret", ""));
    }

    [Fact]
    public void NormalizeLocalReturnUrl_allows_only_local_paths()
    {
        Assert.Equal("/researcher/review", SharedPasswordAuth.NormalizeLocalReturnUrl("/researcher/review", SharedPasswordAuth.ResearcherRole));
        Assert.Equal("/researcher", SharedPasswordAuth.NormalizeLocalReturnUrl("https://example.com", SharedPasswordAuth.ResearcherRole));
        Assert.Equal("/participant", SharedPasswordAuth.NormalizeLocalReturnUrl("//example.com", SharedPasswordAuth.ParticipantRole));
    }
}
