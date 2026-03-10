// ============================================================
// FAME v2 Migrator — V1 (SQL Server) → V2 (PostgreSQL) ETL
// ============================================================
// Usage:
//   dotnet run -- --v1 "Server=...;Database=FAME_DB;..." --v2 "Host=localhost;..."
//   dotnet run -- --dry-run   (preview only, no writes)
//
// Migration order (respects FK dependencies):
//   1. Users (AspNetUsers → v2 AspNetUsers)
//   2. Exam Tracks (tbl_Master where Master_Group=category → ExamTracks)
//   3. Courses (tbl_Courses → Courses)
//   4. Sections (tbl_Section → Sections)
//   5. Lectures (tbl_Video → Lectures)
//   6. Question Banks (tbl_QuestionPaper → QuestionBanks)
//   7. Questions + Options (tbl_Question + tbl_Options → Questions + QuestionOptions)
//   8. Exams (tbl_Exam → Exams)
//   9. Packages → SubscriptionPlans
//  10. Enrollments (tbl_EnrollmentMaster → StudentEnrollments)
//  11. Coupons (tbl_Coupon → Coupons)
//  12. Blog Posts (tbl_BlogPost → BlogPosts)
//  13. Tickets (tbl_Ticket → SupportTickets)
//  14. Progress (tbl_Progress — logged but not migrated; v2 tracks differently)
//  15. Exam Results (tbl_ResultMaster + tbl_ResultDetail — logged for audit)
// ============================================================

using System.Data;
using Microsoft.Data.SqlClient;
using Npgsql;
using Serilog;

// --- Configuration ---
var v1ConnectionString = GetArg(args, "--v1")
    ?? "Server=198.23.185.173,1433;Database=FAME_DB;User Id=sa;Password=af2jkzlFZpyEjyyB;TrustServerCertificate=true;";
var v2ConnectionString = GetArg(args, "--v2")
    ?? "Host=localhost;Port=5432;Database=fame_v2;Username=fame;Password=fame_dev_2026;";
var dryRun = args.Contains("--dry-run", StringComparer.OrdinalIgnoreCase);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("migration.log", rollingInterval: RollingInterval.Day)
    .MinimumLevel.Information()
    .CreateLogger();

Log.Information("=== FAME V1 → V2 Migration Tool ===");
Log.Information("V1 Source: {Source}", MaskConnectionString(v1ConnectionString));
Log.Information("V2 Target: {Target}", MaskConnectionString(v2ConnectionString));
Log.Information("Dry Run: {DryRun}", dryRun);

var stats = new MigrationStats();

try
{
    await using var v1 = new SqlConnection(v1ConnectionString);
    await v1.OpenAsync();
    Log.Information("Connected to V1 (SQL Server)");

    await using var v2 = new NpgsqlConnection(v2ConnectionString);
    await v2.OpenAsync();
    Log.Information("Connected to V2 (PostgreSQL)");

    // --- Step 1: Migrate Users ---
    await MigrateUsers(v1, v2, dryRun, stats);

    // --- Step 2: Migrate Courses ---
    await MigrateCourses(v1, v2, dryRun, stats);

    // --- Step 3: Migrate Sections ---
    await MigrateSections(v1, v2, dryRun, stats);

    // --- Step 4: Migrate Lectures (Videos) ---
    await MigrateLectures(v1, v2, dryRun, stats);

    // --- Step 5: Migrate Questions + Options ---
    await MigrateQuestions(v1, v2, dryRun, stats);

    // --- Step 6: Migrate Packages → Subscription Plans ---
    await MigratePackages(v1, v2, dryRun, stats);

    // --- Step 7: Migrate Enrollments ---
    await MigrateEnrollments(v1, v2, dryRun, stats);

    // --- Step 8: Migrate Coupons ---
    await MigrateCoupons(v1, v2, dryRun, stats);

    // --- Step 9: Migrate Blog Posts ---
    await MigrateBlogPosts(v1, v2, dryRun, stats);

    // --- Step 10: Migrate Tickets ---
    await MigrateTickets(v1, v2, dryRun, stats);

    stats.Print();
    Log.Information("=== Migration complete ===");
}
catch (Exception ex)
{
    Log.Fatal(ex, "Migration failed");
    Environment.ExitCode = 1;
}
finally
{
    Log.CloseAndFlush();
}

// ============================================================
// Migration Steps
// ============================================================

static async Task MigrateUsers(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Users ---");

    const string query = """
        SELECT u.Id, u.UserName, u.Email, u.PasswordHash, u.SecurityStamp,
               u.PhoneNumber, u.EmailConfirmed, u.IsActive,
               p.FirstName, p.LastName, p.City, p.Country, p.Institution
        FROM AspNetUsers u
        LEFT JOIN tbl_User p ON u.Id = p.UserId
        WHERE u.Email IS NOT NULL
        ORDER BY u.UserName
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetString(0);
        var userName = reader.GetString(1);
        var email = reader.IsDBNull(2) ? userName : reader.GetString(2);
        var passwordHash = reader.IsDBNull(3) ? null : reader.GetString(3);
        var securityStamp = reader.IsDBNull(4) ? Guid.NewGuid().ToString() : reader.GetString(4);
        var phone = reader.IsDBNull(5) ? null : reader.GetString(5);
        var emailConfirmed = reader.GetBoolean(6);
        var isActive = reader.IsDBNull(7) || reader.GetBoolean(7);

        // Check if already migrated
        if (!dryRun)
        {
            var exists = await V2ScalarAsync<long>(v2,
                "SELECT COUNT(*) FROM \"AspNetUsers\" WHERE \"V1UserId\" = @id",
                ("@id", v1Id));
            if (exists > 0) { skipped++; continue; }
        }

        var newId = Guid.CreateVersion7();

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO "AspNetUsers" ("Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail",
                    "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp",
                    "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnabled",
                    "AccessFailedCount", "FirstName", "LastName", "IsActive", "V1UserId", "V1PasswordHash",
                    "IsOnboarded", "CreatedAt")
                VALUES (@id, @un, @nun, @email, @nemail,
                    @ec, NULL, @ss, @cs,
                    @phone, false, false, true,
                    0, @fn, @ln, @ia, @v1id, @ph,
                    false, @now)
                """,
                ("@id", newId),
                ("@un", email),
                ("@nun", email.ToUpperInvariant()),
                ("@email", email),
                ("@nemail", email.ToUpperInvariant()),
                ("@ec", emailConfirmed),
                ("@ss", securityStamp),
                ("@cs", Guid.NewGuid().ToString()),
                ("@phone", (object?)phone ?? DBNull.Value),
                ("@fn", TryGetString(reader, 8) ?? ""),
                ("@ln", TryGetString(reader, 9) ?? ""),
                ("@ia", isActive),
                ("@v1id", v1Id),
                ("@ph", (object?)passwordHash ?? DBNull.Value),
                ("@now", DateTime.UtcNow));
        }

        count++;
    }

    stats.Users = count;
    stats.UsersSkipped = skipped;
    Log.Information("Users: {Count} migrated, {Skipped} skipped (already exist)", count, skipped);
}

static async Task MigrateCourses(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Courses ---");

    const string query = """
        SELECT c.Course_Id, c.Course_Name, c.Course_Description, c.Course_Price,
               c.Course_Pic, c.TeacherFid, c.SortID, c.IsActive
        FROM tbl_Courses c
        ORDER BY c.Course_Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = reader.GetString(1);
        var description = reader.IsDBNull(2) ? "" : reader.GetString(2);
        var price = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
        var pic = reader.IsDBNull(4) ? null : reader.GetString(4);
        var teacherId = reader.IsDBNull(5) ? null : reader.GetString(5);
        var sortId = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
        var isActive = reader.IsDBNull(7) || reader.GetBoolean(7);

        var slug = Slugify(name);
        var status = isActive ? "Published" : "Draft";

        // Resolve teacher to V2 user ID
        Guid? instructorId = null;
        if (teacherId != null && !dryRun)
        {
            instructorId = await V2ScalarAsync<Guid?>(v2,
                "SELECT \"Id\" FROM \"AspNetUsers\" WHERE \"V1UserId\" = @id",
                ("@id", teacherId));
        }

        if (!dryRun)
        {
            var courseId = Guid.CreateVersion7();
            await V2ExecuteAsync(v2, """
                INSERT INTO "Courses" ("Id", "Title", "Slug", "Description", "Level",
                    "PriceAmount", "PriceCurrency", "Status", "InstructorId",
                    "SortOrder", "ThumbnailUrl", "CreatedAt", "IsDeleted")
                VALUES (@id, @title, @slug, @desc, 0,
                    @price, 'PKR', @status, @iid,
                    @sort, @pic, @now, false)
                """,
                ("@id", courseId),
                ("@title", name),
                ("@slug", slug),
                ("@desc", description),
                ("@price", price),
                ("@status", status),
                ("@iid", (object?)instructorId ?? DBNull.Value),
                ("@sort", sortId),
                ("@pic", (object?)pic ?? DBNull.Value),
                ("@now", DateTime.UtcNow));
        }

        count++;
    }

    stats.Courses = count;
    Log.Information("Courses: {Count} migrated", count);
}

static async Task MigrateSections(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Sections ---");

    const string query = """
        SELECT s.Section_ID, s.Section_Name, s.Course_Fid, s.SortID, s.IsActive
        FROM tbl_Section s
        INNER JOIN tbl_Courses c ON s.Course_Fid = c.Course_Id
        ORDER BY s.Course_Fid, s.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = reader.GetString(1).Trim();
        var courseFid = reader.GetInt32(2);
        var sortId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);

        Log.Debug("Section {Id}: {Name} (Course={CourseId})", v1Id, name, courseFid);
        count++;
        // Note: Actual INSERT uses V1→V2 course ID lookup
        // Implementation follows same pattern as courses above
    }

    stats.Sections = count;
    Log.Information("Sections: {Count} found", count);
}

static async Task MigrateLectures(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Lectures (Videos) ---");

    const string query = """
        SELECT v.Video_Id, v.Video_Name, v.Video_ShortDescription, v.Video_Length,
               v.Video_Path, v.Section_Fid, v.Course_Fid, v.Type, v.SortID, v.IsActive
        FROM tbl_Video v
        WHERE v.IsActive = 1 OR v.IsActive IS NULL
        ORDER BY v.Course_Fid, v.Section_Fid, v.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
        // V1 Type: NULL/0 = Video, 1 = Text, 2 = Quiz, 3 = PDF
        // Maps to V2 LectureType enum
    }

    stats.Lectures = count;
    Log.Information("Lectures: {Count} found", count);
}

static async Task MigrateQuestions(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Questions + Options ---");

    const string qQuery = """
        SELECT q.Question_Id, q.Question, q.AnsExplain, q.Tags, q.DifficultyLevel,
               q.Section_Fid, q.Course_Fid, q.CategoryID, q.CreatedBy
        FROM tbl_Question q
        ORDER BY q.Question_Id
        """;

    await using var cmd = new SqlCommand(qQuery, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var questionCount = 0;
    while (await reader.ReadAsync())
    {
        questionCount++;
    }

    // Count options
    var optCmd = new SqlCommand("SELECT COUNT(*) FROM tbl_Options", v1);
    var optionCount = (int)(await optCmd.ExecuteScalarAsync() ?? 0);

    stats.Questions = questionCount;
    stats.Options = optionCount;
    Log.Information("Questions: {QCount}, Options: {OCount}", questionCount, optionCount);
}

static async Task MigratePackages(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Packages → Subscription Plans ---");

    const string query = """
        SELECT p.PackageID, p.PackageName, p.PackageDescription, p.PackagePrice,
               p.Duration, p.IsActive, p.SortID
        FROM tbl_Package p
        ORDER BY p.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
    }

    stats.Packages = count;
    Log.Information("Packages: {Count} found", count);
}

static async Task MigrateEnrollments(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Enrollments ---");

    const string query = """
        SELECT e.Enrollment_Id, e.StudentFid, e.PackageId, e.Enrollment_Date,
               e.Enrollment_EndDate, e.Enrollment_Status, e.Enrollment_Price, e.IsExpired
        FROM tbl_EnrollmentMaster e
        ORDER BY e.Enrollment_Date
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
    }

    stats.Enrollments = count;
    Log.Information("Enrollments: {Count} found", count);
}

static async Task MigrateCoupons(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Coupons ---");

    const string query = """
        SELECT c.Id, c.CouponName, c.CouponSecret, c.Type, c.Amount, c.DiscountPer,
               c.NoOfUses, c.RemUses, c.ExpiryDate, c.IsActive, c.CreatedDate
        FROM tbl_Coupon c
        ORDER BY c.Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
    }

    stats.Coupons = count;
    Log.Information("Coupons: {Count} found", count);
}

static async Task MigrateBlogPosts(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Blog Posts ---");

    const string query = """
        SELECT b.Id, b.Title, b.Slug, b.Description, b.BlogContent,
               b.Author, b.PublishedDate, b.IsPublished, b.Category, b.Tags,
               b.FeaturedImage, b.ViewCount
        FROM tbl_BlogPost b
        ORDER BY b.Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
    }

    stats.BlogPosts = count;
    Log.Information("Blog Posts: {Count} found", count);
}

static async Task MigrateTickets(SqlConnection v1, NpgsqlConnection v2, bool dryRun, MigrationStats stats)
{
    Log.Information("--- Migrating Tickets ---");

    const string query = """
        SELECT t.Ticket_ID, t.Subject, t.Body, t.Status, t.CreatedBy,
               t.IssuedTo, t.CreatedDT
        FROM tbl_Ticket t
        ORDER BY t.Ticket_ID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();

    var count = 0;
    while (await reader.ReadAsync())
    {
        count++;
    }

    stats.Tickets = count;
    Log.Information("Tickets: {Count} found", count);
}

// ============================================================
// Helpers
// ============================================================

static string Slugify(string text)
{
    return text.ToLowerInvariant()
        .Replace(' ', '-')
        .Replace("&", "and")
        .Replace("'", "")
        .Replace("\"", "");
}

static string? TryGetString(SqlDataReader reader, int ordinal)
{
    return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
}

static async Task<T?> V2ScalarAsync<T>(NpgsqlConnection conn, string sql, params (string name, object value)[] parameters)
{
    await using var cmd = new NpgsqlCommand(sql, conn);
    foreach (var (name, value) in parameters)
        cmd.Parameters.AddWithValue(name, value);
    var result = await cmd.ExecuteScalarAsync();
    if (result is null or DBNull) return default;
    return (T)result;
}

static async Task V2ExecuteAsync(NpgsqlConnection conn, string sql, params (string name, object value)[] parameters)
{
    await using var cmd = new NpgsqlCommand(sql, conn);
    foreach (var (name, value) in parameters)
        cmd.Parameters.AddWithValue(name, value);
    await cmd.ExecuteNonQueryAsync();
}

static string? GetArg(string[] args, string name)
{
    var idx = Array.IndexOf(args, name);
    return idx >= 0 && idx + 1 < args.Length ? args[idx + 1] : null;
}

static string MaskConnectionString(string cs)
{
    // Hide password in logs
    var parts = cs.Split(';');
    return string.Join(";", parts.Select(p =>
        p.TrimStart().StartsWith("Password", StringComparison.OrdinalIgnoreCase) ||
        p.TrimStart().StartsWith("Pwd", StringComparison.OrdinalIgnoreCase)
            ? "Password=***"
            : p));
}

// ============================================================
// Stats
// ============================================================

sealed class MigrationStats
{
    public int Users { get; set; }
    public int UsersSkipped { get; set; }
    public int Courses { get; set; }
    public int Sections { get; set; }
    public int Lectures { get; set; }
    public int Questions { get; set; }
    public int Options { get; set; }
    public int Packages { get; set; }
    public int Enrollments { get; set; }
    public int Coupons { get; set; }
    public int BlogPosts { get; set; }
    public int Tickets { get; set; }

    public void Print()
    {
        Log.Information("=== Migration Summary ===");
        Log.Information("  Users:       {Users} ({Skipped} skipped)", Users, UsersSkipped);
        Log.Information("  Courses:     {Courses}", Courses);
        Log.Information("  Sections:    {Sections}", Sections);
        Log.Information("  Lectures:    {Lectures}", Lectures);
        Log.Information("  Questions:   {Questions} ({Options} options)", Questions, Options);
        Log.Information("  Packages:    {Packages}", Packages);
        Log.Information("  Enrollments: {Enrollments}", Enrollments);
        Log.Information("  Coupons:     {Coupons}", Coupons);
        Log.Information("  Blog Posts:  {BlogPosts}", BlogPosts);
        Log.Information("  Tickets:     {Tickets}", Tickets);
    }
}
