using AILogAnalyzerResearch.Data;
using AILogAnalyzerResearch.Services;

namespace AILogAnalyzerResearch.Tests;

public sealed class ResearchCatalogServiceTests
{
    [Fact]
    public async Task Create_and_assign_normalizes_codes_and_is_idempotent()
    {
        var factory = new TestDbContextFactory();
        var service = new ResearchCatalogService(factory);

        var participant = await TestParticipantAccounts.RegisterAsync(factory, " pro ");
        var task = await service.CreateCodingTaskAsync(new(" t01 ", "Debugging task", null));
        var first = await service.AssignAsync(participant.Id, task.Id);
        var second = await service.AssignAsync(participant.Id, task.Id);

        Assert.Equal("P001", participant.ParticipantCode);
        Assert.Equal("T01", task.TaskCode);
        Assert.Equal("PRO", participant.Course);
        Assert.Equal(first.Id, second.Id);
        Assert.Single(await service.GetAssignmentsAsync());
    }

    [Fact]
    public async Task Duplicate_participant_email_is_rejected()
    {
        var factory = new TestDbContextFactory();
        var service = new ResearchCatalogService(factory);
        await TestParticipantAccounts.RegisterAsync(factory, email: "same@example.edu");

        var exception = await Assert.ThrowsAsync<ResearchValidationException>(
            () => TestParticipantAccounts.RegisterAsync(factory, "PRF", "same@example.edu"));

        Assert.Contains("already exists", exception.Message);
    }

    [Fact]
    public async Task Unsafe_codes_and_outcomes_above_the_scale_are_rejected()
    {
        var factory = new TestDbContextFactory();
        var service = new ResearchCatalogService(factory);
        await Assert.ThrowsAsync<ResearchValidationException>(
            () => TestParticipantAccounts.RegisterAsync(factory, "TOOLONG", "p002@example.edu"));
        var participant = await TestParticipantAccounts.RegisterAsync(factory);
        await Assert.ThrowsAsync<ResearchValidationException>(
            () => service.UpsertOutcomeAsync(participant.Id, "PostTest", 101, 100));
    }
}
