using System.ComponentModel.DataAnnotations;
using AILogAnalyzerResearch.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AILogAnalyzerResearch.Services;

public sealed class ParticipantAccountService(
    IDbContextFactory<ResearchDbContext> contextFactory,
    IPasswordHasher<Participant> passwordHasher)
{
    public const string DefaultTaskCode = "CHECKING";
    public const string DefaultTaskTitle = "Checking";

    public const string LegacyPasswordMarker = "LEGACY_ACCOUNT_REQUIRES_REGISTRATION";
    public const string SharedPasswordAccountMarker = "SHARED_PASSWORD_ACCOUNT";

    public async Task<Participant> SignInOrCreateWithSharedPasswordAsync(
        ParticipantSharedLoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var normalizedEmail = NormalizeEmailForLookup(email);
        var courseCode = ParticipantCourseCatalog.NormalizeAndValidate(request.CourseCode);

        for (var attempt = 0; attempt < 3; attempt++)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            var participant = await db.Participants
                .FirstOrDefaultAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken);

            if (participant is not null)
            {
                if (participant.PasswordHash != SharedPasswordAccountMarker)
                {
                    // Move an existing personal-password account to the shared-password flow once.
                    participant.Course = courseCode;
                    participant.PasswordHash = SharedPasswordAccountMarker;
                }
                else if (!string.Equals(participant.Course, courseCode, StringComparison.Ordinal))
                {
                    throw new ResearchValidationException("The selected subject does not match this email account.");
                }

                participant.LastLoginAt = DateTimeOffset.UtcNow;
                await db.SaveChangesAsync(cancellationToken);
                await EnsureDefaultCheckingAssignmentAsync(participant.Id, cancellationToken);
                return participant;
            }

            participant = new Participant
            {
                ParticipantCode = await GenerateNextParticipantCodeAsync(db, cancellationToken),
                Email = email,
                NormalizedEmail = normalizedEmail,
                Course = courseCode,
                PasswordHash = SharedPasswordAccountMarker,
                LastLoginAt = DateTimeOffset.UtcNow
            };
            db.Participants.Add(participant);

            try
            {
                await db.SaveChangesAsync(cancellationToken);
                await EnsureDefaultCheckingAssignmentAsync(participant.Id, cancellationToken);
                return participant;
            }
            catch (DbUpdateException) when (attempt < 2)
            {
                // Another first login may have created the same email or P-number.
            }
            catch (DbUpdateException exception)
            {
                throw new ResearchValidationException("The participant account could not be created. Please try again.", exception);
            }
        }

        throw new ResearchValidationException("The participant account could not be created. Please try again.");
    }

    private async Task EnsureDefaultCheckingAssignmentAsync(Guid participantId, CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < 3; attempt++)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            var task = await db.CodingTasks.FirstOrDefaultAsync(
                item => item.TaskCode == DefaultTaskCode,
                cancellationToken);

            if (task is null)
            {
                task = new CodingTask
                {
                    TaskCode = DefaultTaskCode,
                    Title = DefaultTaskTitle,
                    Description = "Default checking task automatically assigned to every participant.",
                    IsActive = true
                };
                db.CodingTasks.Add(task);
            }
            else if (!task.IsActive)
            {
                task.IsActive = true;
            }

            var alreadyAssigned = await db.TaskAssignments.AnyAsync(
                item => item.ParticipantId == participantId && item.CodingTaskId == task.Id,
                cancellationToken);
            if (alreadyAssigned)
            {
                if (db.ChangeTracker.HasChanges()) await db.SaveChangesAsync(cancellationToken);
                return;
            }

            db.TaskAssignments.Add(new TaskAssignment { ParticipantId = participantId, CodingTaskId = task.Id });
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return;
            }
            catch (DbUpdateException) when (attempt < 2)
            {
                // Another participant login may have created the default task or assignment concurrently.
            }
        }

        throw new ResearchValidationException("The default Checking task could not be assigned. Please sign in again.");
    }

    public async Task<Participant> RegisterAsync(
        RegisterParticipantRequest request,
        CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var normalizedEmail = NormalizeEmailForLookup(email);
        var courseCode = ResearchCatalogService.NormalizeCode(request.CourseCode, 6, "Course code");
        ValidatePassword(request.Password, request.ConfirmPassword);

        for (var attempt = 0; attempt < 3; attempt++)
        {
            await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
            if (await db.Participants.AnyAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken))
            {
                throw new ResearchValidationException("An account already exists for this email address.");
            }

            var participant = new Participant
            {
                ParticipantCode = await GenerateNextParticipantCodeAsync(db, cancellationToken),
                Email = email,
                NormalizedEmail = normalizedEmail,
                Course = courseCode
            };
            participant.PasswordHash = passwordHasher.HashPassword(participant, request.Password);
            db.Participants.Add(participant);

            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return participant;
            }
            catch (DbUpdateException) when (attempt < 2)
            {
                // A concurrent registration may have taken this P-number.
                // Recalculate with a fresh context and retry.
            }
            catch (DbUpdateException exception)
            {
                throw new ResearchValidationException("The participant account could not be created. Please try again.", exception);
            }
        }

        throw new ResearchValidationException("The participant account could not be created. Please try again.");
    }

    public async Task<Participant?> AuthenticateAsync(
        ParticipantLoginRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrEmpty(request.Password))
        {
            return null;
        }

        var normalizedEmail = NormalizeEmailForLookup(request.Email);
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var participant = await db.Participants
            .FirstOrDefaultAsync(item => item.NormalizedEmail == normalizedEmail, cancellationToken);
        if (participant is null)
        {
            return null;
        }

        var result = passwordHasher.VerifyHashedPassword(participant, participant.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            participant.PasswordHash = passwordHasher.HashPassword(participant, request.Password);
        }

        participant.LastLoginAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return participant;
    }

    public async Task<Participant> GetParticipantAsync(Guid participantId, CancellationToken cancellationToken = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Participants.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == participantId, cancellationToken)
            ?? throw new ResearchNotFoundException("Participant account was not found.");
    }

    internal static string NormalizeEmail(string value)
    {
        var email = ResearchCatalogService.RequireText(value, 254, "Email address").ToLowerInvariant();
        if (!new EmailAddressAttribute().IsValid(email))
        {
            throw new ResearchValidationException("Enter a valid email address.");
        }

        return email;
    }

    internal static string NormalizeEmailForLookup(string value) =>
        (value ?? string.Empty).Trim().ToUpperInvariant();

    internal static async Task<string> GenerateNextParticipantCodeAsync(
        ResearchDbContext db,
        CancellationToken cancellationToken = default)
    {
        var codes = await db.Participants.AsNoTracking()
            .Select(item => item.ParticipantCode)
            .ToListAsync(cancellationToken);
        var highestNumber = 0;
        foreach (var code in codes)
        {
            if (code.Length > 1 &&
                code[0] is 'P' or 'p' &&
                int.TryParse(code.AsSpan(1), out var number))
            {
                highestNumber = Math.Max(highestNumber, number);
            }
        }

        return $"P{highestNumber + 1:D3}";
    }

    internal static void ValidatePassword(string password, string confirmPassword)
    {
        if (string.IsNullOrEmpty(password) || password.Length < 8)
        {
            throw new ResearchValidationException("Password must contain at least 8 characters.");
        }

        if (password.Length > 128)
        {
            throw new ResearchValidationException("Password cannot exceed 128 characters.");
        }

        if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
        {
            throw new ResearchValidationException("Password confirmation does not match.");
        }
    }
}
