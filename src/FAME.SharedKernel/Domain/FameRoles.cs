namespace FAME.SharedKernel.Domain;

/// <summary>
/// Defines the roles available in FAME v2.
/// Maps to values in AspNetRoles table.
/// </summary>
public static class FameRoles
{
    public const string SuperAdmin = nameof(SuperAdmin);
    public const string Admin = nameof(Admin);
    public const string AcademicManager = nameof(AcademicManager);
    public const string ContentEditor = nameof(ContentEditor);
    public const string SupportAgent = nameof(SupportAgent);
    public const string FinanceStaff = nameof(FinanceStaff);
    public const string Instructor = nameof(Instructor);
    public const string Student = nameof(Student);

    /// <summary>All roles in the system for seeding purposes.</summary>
    public static readonly string[] All =
    [
        SuperAdmin,
        Admin,
        AcademicManager,
        ContentEditor,
        SupportAgent,
        FinanceStaff,
        Instructor,
        Student
    ];

    /// <summary>Roles that have access to the admin panel.</summary>
    public static readonly string[] AdminPanel =
    [
        SuperAdmin,
        Admin,
        AcademicManager,
        ContentEditor,
        SupportAgent,
        FinanceStaff
    ];

    /// <summary>Roles that can manage content (courses, lectures, questions).</summary>
    public static readonly string[] ContentManagers =
    [
        SuperAdmin,
        Admin,
        AcademicManager,
        ContentEditor,
        Instructor
    ];
}
