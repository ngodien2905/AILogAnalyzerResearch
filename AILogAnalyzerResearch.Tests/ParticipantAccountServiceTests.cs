using AILogAnalyzerResearch.Data;
using AILogAnalyzerResearch.Services;
using Microsoft.AspNetCore.Identity;

namespace AILogAnalyzerResearch.Tests;

public sealed class ParticipantAccountServiceTests
{
    [Fact]
    public async Task Shared_login_creates_one_participant_id_and_reuses_it_for_the_same_email()
    {
        var factory = new TestDbContextFactory();
        var service = new ParticipantAccountService(factory, new PasswordHasher<Participant>());

        var firstLogin = await service.SignInOrCreateWithSharedPasswordAsync(
            new ParticipantSharedLoginRequest(" Student@fpt.edu.vn ", "nwc203c"));
        var secondLogin = await service.SignInOrCreateWithSharedPasswordAsync(
            new ParticipantSharedLoginRequest("STUDENT@FPT.EDU.VN", "NWC203C"));

        Assert.Equal("P001", firstLogin.ParticipantCode);
        Assert.Equal("NWC203C", firstLogin.Course);
        Assert.Equal(ParticipantAccountService.SharedPasswordAccountMarker, firstLogin.PasswordHash);
        Assert.Equal(firstLogin.Id, secondLogin.Id);
    }

    [Theory]
    [InlineData("not-an-email", "PRF192")]
    [InlineData("student@fpt.edu.vn", "NOT_IT")]
    public async Task Shared_login_rejects_invalid_email_or_unknown_subject(string email, string courseCode)
    {
        var factory = new TestDbContextFactory();
        var service = new ParticipantAccountService(factory, new PasswordHasher<Participant>());

        await Assert.ThrowsAsync<ResearchValidationException>(() =>
            service.SignInOrCreateWithSharedPasswordAsync(new ParticipantSharedLoginRequest(email, courseCode)));
    }

    [Fact]
    public async Task Shared_login_rejects_a_different_subject_after_account_creation()
    {
        var factory = new TestDbContextFactory();
        var service = new ParticipantAccountService(factory, new PasswordHasher<Participant>());
        await service.SignInOrCreateWithSharedPasswordAsync(
            new ParticipantSharedLoginRequest("student@fpt.edu.vn", "PRF192"));

        await Assert.ThrowsAsync<ResearchValidationException>(() =>
            service.SignInOrCreateWithSharedPasswordAsync(
                new ParticipantSharedLoginRequest("student@fpt.edu.vn", "SWP391")));
    }

    [Fact]
    public async Task Registration_generates_internal_and_sequential_participant_ids_and_normalizes_course_code()
    {
        var factory = new TestDbContextFactory();
        var service = new ParticipantAccountService(factory, new PasswordHasher<Participant>());

        var participant = await service.RegisterAsync(new RegisterParticipantRequest(
            " Student@Example.edu ", " prn221 ", "password123", "password123"));

        Assert.NotEqual(Guid.Empty, participant.Id);
        Assert.Equal("student@example.edu", participant.Email);
        Assert.Equal("P001", participant.ParticipantCode);
        Assert.Equal("PRN221", participant.Course);
        Assert.NotEqual("password123", participant.PasswordHash);

        var second = await service.RegisterAsync(new RegisterParticipantRequest(
            "second@example.edu", " swp391 ", "password123", "password123"));
        Assert.Equal("P002", second.ParticipantCode);
    }

    [Fact]
    public async Task Participant_can_authenticate_with_email_and_password()
    {
        var factory = new TestDbContextFactory();
        var service = new ParticipantAccountService(factory, new PasswordHasher<Participant>());
        var registered = await service.RegisterAsync(new RegisterParticipantRequest(
            "student@example.edu", "PRN221", "password123", "password123"));

        var authenticated = await service.AuthenticateAsync(new ParticipantLoginRequest(
            "STUDENT@example.edu", "password123"));

        Assert.Equal(registered.Id, authenticated?.Id);
        Assert.Null(await service.AuthenticateAsync(new ParticipantLoginRequest("student@example.edu", "wrong-password")));
    }
}
