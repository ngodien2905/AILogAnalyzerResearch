namespace AILogAnalyzerResearch.Services;

public sealed record ParticipantCourseOption(string Code, string Name);

public static class ParticipantCourseCatalog
{
    public static IReadOnlyList<ParticipantCourseOption> Courses { get; } =
    [
        new("CEA201", "Computer Organization and Architecture"),
        new("CSI104", "Introduction to Computer Science"),
        new("PRF192", "Programming Fundamentals"),
        new("NWC203C", "Computer Networking"),
        new("OSG202", "Operating Systems"),
        new("PRO192", "Object-Oriented Programming"),
        new("CSD201", "Data Structures and Algorithms"),
        new("DBI202", "Introduction to Databases"),
        new("LAB211", "OOP with Java Lab"),
        new("WED201C", "Web Design"),
        new("IOT102", "Internet of Things"),
        new("PRJ301", "Java Web Application Development"),
        new("SWE201C", "Introduction to Software Engineering"),
        new("ITE302C", "Ethics in IT"),
        new("SWP391", "Software Development Project"),
        new("SWR302", "Software Requirement"),
        new("SWT301", "Software Testing"),
        new("SWD392", "Software Architecture and Design"),
        new("PRM392", "Mobile Programming"),
        new("WDU203C", "UI UX Design"),
        new("SE_GRA_ELE", "Graduation Elective Software Engineering")
    ];

    public static string NormalizeAndValidate(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().ToUpperInvariant();
        if (!Courses.Any(course => course.Code == normalized))
        {
            throw new ResearchValidationException("Select a valid information technology subject.");
        }

        return normalized;
    }
}
