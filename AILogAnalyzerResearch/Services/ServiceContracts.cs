using AILogAnalyzerResearch.Data;

namespace AILogAnalyzerResearch.Services;

public sealed class ResearchValidationException : Exception
{
    public ResearchValidationException(string message) : base(message) { }
    public ResearchValidationException(string message, Exception innerException) : base(message, innerException) { }
}

public sealed class ResearchNotFoundException(string message) : Exception(message);

public sealed record RegisterParticipantRequest(
    string Email,
    string CourseCode,
    string Password,
    string ConfirmPassword);

public sealed record ParticipantLoginRequest(string Email, string Password);

public sealed record ParticipantSharedLoginRequest(string Email, string CourseCode);

public sealed record CreateCodingTaskRequest(string TaskCode, string Title, string? Description);

public sealed record CreateInteractionRequest(
    Guid TaskAssignmentId,
    string Platform,
    AiPlan Plan,
    string Prompt,
    string Response,
    DateTimeOffset? OccurredAt = null,
    UsageCategory PreliminaryCategory = UsageCategory.Unclassified,
    string Source = "Manual");

public sealed record ImportIssue(int RowNumber, string Message);

public sealed record InteractionImportResult(
    int TotalRows,
    int ImportedRows,
    int InvalidRows,
    int DuplicateRows,
    int RejectedRows,
    IReadOnlyList<ImportIssue> Issues);

public sealed record ReviewInteractionRequest(
    UsageCategory Category,
    ReviewStatus Status,
    bool IsValid,
    string? ReviewerNote = null,
    string? ValidationNote = null);

public sealed record InteractionReviewItem(
    Guid InteractionId,
    string ParticipantCode,
    string TaskCode,
    string Platform,
    string Prompt,
    string Response,
    DateTimeOffset OccurredAt,
    bool IsValid,
    string? ValidationNote,
    UsageCategory Category,
    ReviewStatus ReviewStatus,
    string? ReviewerNote);

public sealed record CreateAssessmentRequest(
    decimal Correctness,
    decimal CodeQuality,
    decimal SolutionEfficiency,
    decimal TestingErrorHandling,
    decimal AbilityToExplain,
    string? Notes = null);

public sealed record SubmissionDownload(string FileName, string ContentType, Stream Content);

public sealed record ResearchExportFile(string FileName, string ContentType, byte[] Content);

public sealed record CategoryMetric(UsageCategory Category, int Count, decimal Percentage);

public sealed record AssignmentMetrics(
    Guid AssignmentId,
    string TaskCode,
    string TaskTitle,
    int ReviewedPromptCount,
    IReadOnlyList<CategoryMetric> Categories,
    decimal? CodingScore,
    bool HasSubmission,
    bool HasAssessment);

public sealed record ResearchOutcomeValue(string MetricName, decimal Value, decimal? ScaleMaximum);

public sealed record ParticipantResearchSummary(
    Guid ParticipantId,
    string ParticipantCode,
    string Course,
    string? ResearchGroup,
    int ReviewedPromptCount,
    IReadOnlyList<CategoryMetric> Categories,
    IReadOnlyList<AssignmentMetrics> Assignments,
    IReadOnlyList<ResearchOutcomeValue> Outcomes);

public sealed record DashboardMetrics(
    int ParticipantCount,
    int CodingTaskCount,
    int InteractionCount,
    int PendingReviewCount,
    int InvalidInteractionCount,
    int SubmissionCount,
    int AssessmentCount);
