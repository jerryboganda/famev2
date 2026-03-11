// ============================================================
// FAME v2 Migrator — V1 (SQL Server) → V2 (PostgreSQL) ETL
// ============================================================
// SAFETY: All V1 operations are READ-ONLY SELECT queries.
//         No writes, no locks, no schema changes on V1.
//         Zero downtime guaranteed for the production V1 LMS.
//
// Usage:
//   dotnet run -- --v1 "Server=...;Database=FAME_DB;..." --v2 "Host=localhost;..."
//   dotnet run -- --dry-run   (preview only, no writes to V2)
//   dotnet run -- --batch-size 5000  (default 5000 for large tables)
//
// Prerequisites:
//   V2 PostgreSQL database schema must already exist (run EF Core migrations first).
//
// Migration order (respects FK dependencies):
//   1.  Roles
//   2.  Users (AspNetUsers + tbl_User → users)
//   3.  User-Role assignments
//   4.  Courses
//   5.  Sections
//   6.  Lectures (from tbl_Video)
//   7.  Question Banks (from tbl_QuestionPaper)
//   8.  Questions + Options
//   9.  Exams + Exam-Question links
//   10. Subscription Plans (from tbl_Package + tbl_PackageDuration)
//   11. Enrollments
//   12. Coupons
//   13. Blog Posts
//   14. Support Tickets + Replies
//   15. Course Progress
//   16. Exam Results (exam_attempts + attempt_answers) — batched
//   17. Ambassadors + Referral Codes
//   18. Settings → Feature Flags
// ============================================================

using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Npgsql;
using NpgsqlTypes;
using Serilog;

// --- Configuration ---
var v1Cs = GetArg(args, "--v1")
    ?? "Server=198.23.185.173,1433;Database=FAME_DB;User Id=sa;Password=af2jkzlFZpyEjyyB;TrustServerCertificate=true;";
var v2Cs = GetArg(args, "--v2")
    ?? "Host=localhost;Port=5432;Database=fame_v2;Username=fame;Password=fame_dev_2026;";
var dryRun = args.Contains("--dry-run", StringComparer.OrdinalIgnoreCase);
var batchSize = int.TryParse(GetArg(args, "--batch-size"), out var bs) ? bs : 5000;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("migration.log", rollingInterval: RollingInterval.Day)
    .MinimumLevel.Information()
    .CreateLogger();

Log.Information("=== FAME V1 -> V2 Data Migration Tool ===");
Log.Information("V1 Source: {Source}", MaskConnectionString(v1Cs));
Log.Information("V2 Target: {Target}", MaskConnectionString(v2Cs));
Log.Information("Dry Run: {DryRun} | Batch Size: {BatchSize}", dryRun, batchSize);

// --- ID Mapping Dictionaries (V1 int/string -> V2 Guid) ---
var userMap = new Dictionary<string, Guid>();
var roleMap = new Dictionary<string, Guid>();
var courseMap = new Dictionary<int, Guid>();
var sectionMap = new Dictionary<int, Guid>();
var lectureMap = new Dictionary<int, Guid>();
var questionBankMap = new Dictionary<int, Guid>();
var questionMap = new Dictionary<int, Guid>();
var optionMap = new Dictionary<int, Guid>();
var examMap = new Dictionary<int, Guid>();
var planMap = new Dictionary<int, Guid>();
var couponMap = new Dictionary<int, Guid>();
var ticketMap = new Dictionary<int, Guid>();
var ambassadorMap = new Dictionary<int, Guid>();
var resultMap = new Dictionary<int, Guid>();
var stats = new MigrationStats();

try
{
    await using var v1 = new SqlConnection(v1Cs);
    await v1.OpenAsync();
    Log.Information("Connected to V1 (SQL Server) - READ-ONLY mode");

    await using var v2 = new NpgsqlConnection(v2Cs);
    await v2.OpenAsync();
    Log.Information("Connected to V2 (PostgreSQL)");

    // Pre-create a default exam track for courses without an explicit track
    var defaultTrackId = await EnsureDefaultExamTrack(v2, dryRun);

    await MigrateRoles(v1, v2, dryRun, roleMap, stats);
    await MigrateUsers(v1, v2, dryRun, userMap, stats);
    await MigrateUserRoles(v1, v2, dryRun, userMap, roleMap, stats);
    await MigrateCourses(v1, v2, dryRun, userMap, courseMap, defaultTrackId, stats);
    await MigrateSections(v1, v2, dryRun, courseMap, sectionMap, stats);
    await MigrateLectures(v1, v2, dryRun, sectionMap, lectureMap, stats);
    await MigrateQuestionBanks(v1, v2, dryRun, questionBankMap, stats);
    await MigrateQuestions(v1, v2, dryRun, v1, questionBankMap, questionMap, optionMap, stats);
    await MigrateExams(v1, v2, dryRun, questionBankMap, questionMap, examMap, stats);
    await MigratePackages(v1, v2, dryRun, planMap, stats);
    await MigrateEnrollments(v1, v2, dryRun, userMap, planMap, stats);
    await MigrateCoupons(v1, v2, dryRun, couponMap, stats);
    await MigrateBlogPosts(v1, v2, dryRun, userMap, stats);
    await MigrateTickets(v1, v2, dryRun, userMap, ticketMap, stats);
    await MigrateProgress(v1, v2, dryRun, userMap, lectureMap, courseMap, stats);
    await MigrateResults(v1, v2, dryRun, userMap, examMap, questionMap, optionMap, resultMap, batchSize, stats);
    await MigrateAmbassadors(v1, v2, dryRun, userMap, ambassadorMap, stats);
    await MigrateSettings(v1, v2, dryRun, stats);

    stats.Print();
    Log.Information("=== Migration Complete - V1 was NOT modified ===");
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
// Step 0: Ensure default ExamTrack exists
// ============================================================
static async Task<Guid> EnsureDefaultExamTrack(NpgsqlConnection v2, bool dryRun)
{
    var existing = await V2ScalarAsync<Guid?>(v2,
        "SELECT \"Id\" FROM exam_tracks WHERE \"Slug\" = 'general'");
    if (existing.HasValue) { Log.Information("Default ExamTrack already exists: {Id}", existing.Value); return existing.Value; }

    var id = Guid.CreateVersion7();
    if (!dryRun)
    {
        await V2ExecuteAsync(v2, """
            INSERT INTO exam_tracks ("Id", "Name", "Slug", "Description", "IconUrl",
                "IsActive", "SortOrder", "CreatedAt", "IsDeleted")
            VALUES (@id, 'General', 'general', 'Default track from V1 migration',
                NULL, true, 0, @now, false)
            """,
            ("@id", id), ("@now", DateTimeOffset.UtcNow));
    }
    Log.Information("Created default ExamTrack: {Id}", id);
    return id;
}

// ============================================================
// Step 1: Roles
// ============================================================
static async Task MigrateRoles(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> roleMap, MigrationStats stats)
{
    Log.Information("--- Step 1: Migrating Roles ---");
    const string query = "SELECT Id, Name FROM AspNetRoles ORDER BY Name";
    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetString(0).Trim();
        var name = reader.GetString(1).Trim();

        var existingId = await V2ScalarAsync<Guid?>(v2,
            "SELECT \"Id\" FROM roles WHERE \"NormalizedName\" = @n", ("@n", name.ToUpperInvariant()));
        if (existingId.HasValue) { roleMap[v1Id] = existingId.Value; skipped++; continue; }

        var newId = Guid.CreateVersion7();
        roleMap[v1Id] = newId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO roles ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
                VALUES (@id, @name, @nname, @cs)
                """, ("@id", newId), ("@name", name), ("@nname", name.ToUpperInvariant()),
                ("@cs", Guid.NewGuid().ToString()));
        }
        count++;
    }
    stats.Roles = count;
    Log.Information("  Roles: {Count} migrated, {Skipped} already existed", count, skipped);
}

// ============================================================
// Step 2: Users
// ============================================================
static async Task MigrateUsers(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, MigrationStats stats)
{
    Log.Information("--- Step 2: Migrating Users ---");
    const string query = """
        SELECT u.Id, u.UserName, u.Email, u.PasswordHash, u.SecurityStamp,
               u.PhoneNumber, u.EmailConfirmed, u.IsActive, u.LockoutEnabled,
               p.FirstName, p.LastName, p.City, p.Institute, p.CountryID,
               p.User_Pic, p.ExamType, p.CreateDT
        FROM AspNetUsers u
        LEFT JOIN tbl_User p ON u.Id = p.User_AspUser
        WHERE u.Email IS NOT NULL
        ORDER BY u.UserName
        """;

    await using var cmd = new SqlCommand(query, v1);
    cmd.CommandTimeout = 120;
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetString(0).Trim();
        var userName = reader.GetString(1).Trim();
        var email = (TryGetString(reader, 2) ?? userName).Trim().ToLowerInvariant();
        var passwordHash = TryGetString(reader, 3);
        var securityStamp = TryGetString(reader, 4) ?? Guid.NewGuid().ToString();
        var phone = TryGetString(reader, 5);
        var emailConfirmed = reader.GetBoolean(6);
        var isActive = reader.IsDBNull(7) || reader.GetBoolean(7);
        var lockoutEnabled = reader.GetBoolean(8);
        var firstName = TryGetString(reader, 9) ?? "";
        var lastName = TryGetString(reader, 10) ?? "";
        var city = TryGetString(reader, 11);
        var institution = TryGetString(reader, 12);
        var userPic = TryGetString(reader, 14);
        var examType = TryGetString(reader, 15);
        var createDt = reader.IsDBNull(16) ? (DateTime?)null : reader.GetDateTime(16);

        var existingId = await V2ScalarAsync<Guid?>(v2,
            "SELECT \"Id\" FROM users WHERE \"V1UserId\" = @v1id", ("@v1id", v1Id));
        if (existingId.HasValue) { userMap[v1Id] = existingId.Value; skipped++; continue; }

        var newId = Guid.CreateVersion7();
        userMap[v1Id] = newId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO users ("Id", "UserName", "NormalizedUserName", "Email", "NormalizedEmail",
                    "EmailConfirmed", "PasswordHash", "SecurityStamp", "ConcurrencyStamp",
                    "PhoneNumber", "PhoneNumberConfirmed", "TwoFactorEnabled", "LockoutEnabled",
                    "AccessFailedCount", "FirstName", "LastName", "City", "Institution",
                    "ExamTrackPreference", "AvatarUrl", "IsActive", "V1UserId", "V1PasswordHash",
                    "IsOnboarded", "CreatedAt")
                VALUES (@id, @un, @nun, @email, @nemail,
                    @ec, NULL, @ss, @cs,
                    @phone, false, false, @le,
                    0, @fn, @ln, @city, @inst,
                    @etp, @pic, @ia, @v1id, @ph,
                    false, @now)
                """,
                ("@id", newId), ("@un", email), ("@nun", email.ToUpperInvariant()),
                ("@email", email), ("@nemail", email.ToUpperInvariant()),
                ("@ec", emailConfirmed), ("@ss", securityStamp),
                ("@cs", Guid.NewGuid().ToString()),
                ("@phone", (object?)phone ?? DBNull.Value), ("@le", lockoutEnabled),
                ("@fn", firstName), ("@ln", lastName),
                ("@city", (object?)city ?? DBNull.Value),
                ("@inst", (object?)institution ?? DBNull.Value),
                ("@etp", (object?)examType ?? DBNull.Value),
                ("@pic", (object?)userPic ?? DBNull.Value),
                ("@ia", isActive), ("@v1id", v1Id),
                ("@ph", (object?)passwordHash ?? DBNull.Value),
                ("@now", createDt.HasValue
                    ? new DateTimeOffset(createDt.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Users = count;
    stats.UsersSkipped = skipped;
    Log.Information("  Users: {Count} migrated, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 3: User-Role Assignments
// ============================================================
static async Task MigrateUserRoles(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<string, Guid> roleMap, MigrationStats stats)
{
    Log.Information("--- Step 3: Migrating User-Role Assignments ---");
    const string query = "SELECT UserId, RoleId FROM AspNetUserRoles";
    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1UserId = reader.GetString(0).Trim();
        var v1RoleId = reader.GetString(1).Trim();

        if (!userMap.TryGetValue(v1UserId, out var v2UserId) ||
            !roleMap.TryGetValue(v1RoleId, out var v2RoleId))
        { skipped++; continue; }

        if (!dryRun)
        {
            var exists = await V2ScalarAsync<long>(v2,
                "SELECT COUNT(*) FROM user_roles WHERE \"UserId\" = @uid AND \"RoleId\" = @rid",
                ("@uid", v2UserId), ("@rid", v2RoleId));
            if (exists > 0) { skipped++; continue; }

            await V2ExecuteAsync(v2, """
                INSERT INTO user_roles ("UserId", "RoleId") VALUES (@uid, @rid)
                """, ("@uid", v2UserId), ("@rid", v2RoleId));
        }
        count++;
    }
    stats.UserRoles = count;
    Log.Information("  User-Roles: {Count} migrated, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 4: Courses
// ============================================================
static async Task MigrateCourses(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> courseMap,
    Guid defaultTrackId, MigrationStats stats)
{
    Log.Information("--- Step 4: Migrating Courses ---");
    const string query = """
        SELECT c.Course_Id, c.Course_Name, c.Course_Description, c.Course_Price,
               c.Course_Pic, c.TeacherFid, c.SortID, c.IsActive
        FROM tbl_Courses c ORDER BY c.Course_Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var slugs = new HashSet<string>();

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = reader.GetString(1).Trim();
        var description = TryGetString(reader, 2) ?? "";
        var price = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
        var pic = TryGetString(reader, 4);
        var teacherId = TryGetString(reader, 5);
        var sortId = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
        var isActive = reader.IsDBNull(7) || reader.GetBoolean(7);

        var slug = UniqueSlug(Slugify(name), slugs);
        Guid? instructorId = null;
        if (teacherId != null && userMap.TryGetValue(teacherId, out var uid))
            instructorId = uid;

        var courseId = Guid.CreateVersion7();
        courseMap[v1Id] = courseId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO courses ("Id", "Title", "Slug", "Description", "Level",
                    "PricePkr", "PriceUsd", "Status", "InstructorId",
                    "SortOrder", "ThumbnailUrl", "ExamTrackId", "CreatedAt", "IsDeleted",
                    "DurationMinutes", "LectureCount", "IsFeatured")
                VALUES (@id, @title, @slug, @desc, 'Beginner',
                    @price, 0, @status, @iid,
                    @sort, @pic, @track, @now, false, 0, 0, false)
                """,
                ("@id", courseId), ("@title", name), ("@slug", slug),
                ("@desc", description), ("@price", price),
                ("@status", isActive ? "Published" : "Draft"),
                ("@iid", (object?)instructorId ?? DBNull.Value),
                ("@sort", sortId), ("@pic", (object?)pic ?? DBNull.Value),
                ("@track", defaultTrackId),
                ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Courses = count;
    Log.Information("  Courses: {Count} migrated", count);
}

// ============================================================
// Step 5: Sections
// ============================================================
static async Task MigrateSections(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> courseMap, Dictionary<int, Guid> sectionMap, MigrationStats stats)
{
    Log.Information("--- Step 5: Migrating Sections ---");
    const string query = """
        SELECT s.Section_ID, s.Section_Name, s.Course_Fid, s.SortID, s.IsActive
        FROM tbl_Section s INNER JOIN tbl_Courses c ON s.Course_Fid = c.Course_Id
        ORDER BY s.Course_Fid, s.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = reader.GetString(1).Trim();
        var courseFid = reader.GetInt32(2);
        var sortId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
        var isActive = reader.IsDBNull(4) || reader.GetBoolean(4);

        if (!courseMap.TryGetValue(courseFid, out var v2CourseId)) { skipped++; continue; }

        var sectionId = Guid.CreateVersion7();
        sectionMap[v1Id] = sectionId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO sections ("Id", "Title", "Description", "SortOrder",
                    "IsPublished", "CourseId", "CreatedAt")
                VALUES (@id, @title, '', @sort, @pub, @cid, @now)
                """,
                ("@id", sectionId), ("@title", name), ("@sort", sortId),
                ("@pub", isActive), ("@cid", v2CourseId), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Sections = count;
    Log.Information("  Sections: {Count} migrated, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 6: Lectures (from tbl_Video)
// ============================================================
static async Task MigrateLectures(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> sectionMap, Dictionary<int, Guid> lectureMap, MigrationStats stats)
{
    Log.Information("--- Step 6: Migrating Lectures ---");
    const string query = """
        SELECT v.Video_Id, v.Video_Name, v.Video_ShortDescription, v.Video_Length,
               v.Video_Path, v.Section_Fid, v.Course_Fid, v.Type, v.SortID, v.IsActive
        FROM tbl_Video v ORDER BY v.Course_Fid, v.Section_Fid, v.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    cmd.CommandTimeout = 120;
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = reader.GetString(1).Trim();
        var description = TryGetString(reader, 2) ?? "";
        var length = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
        var videoPath = reader.GetString(4).Trim();
        var sectionFid = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5);
        var type = reader.IsDBNull(7) ? 0 : reader.GetInt32(7);
        var sortId = reader.IsDBNull(8) ? 0 : reader.GetInt32(8);
        var isActive = reader.IsDBNull(9) || reader.GetBoolean(9);

        Guid? v2SectionId = null;
        if (sectionFid.HasValue && sectionMap.TryGetValue(sectionFid.Value, out var secId))
            v2SectionId = secId;

        if (v2SectionId is null) { skipped++; continue; }

        var lectureId = Guid.CreateVersion7();
        lectureMap[v1Id] = lectureId;

        var lectureType = type switch { 1 => "Text", 2 => "Quiz", 3 => "Pdf", _ => "Video" };

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO lectures ("Id", "Title", "Description", "Type", "VideoUrl",
                    "DurationMinutes", "IsFreePreview", "IsPublished", "SortOrder",
                    "SectionId", "CreatedAt")
                VALUES (@id, @title, @desc, @type, @url,
                    @dur, false, @pub, @sort, @sid, @now)
                """,
                ("@id", lectureId), ("@title", name), ("@desc", description),
                ("@type", lectureType), ("@url", videoPath),
                ("@dur", (int)Math.Round((double)length)),
                ("@pub", isActive), ("@sort", sortId),
                ("@sid", v2SectionId), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Lectures = count;
    Log.Information("  Lectures: {Count} migrated, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 7: Question Banks (from tbl_QuestionPaper)
// ============================================================
static async Task MigrateQuestionBanks(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> questionBankMap, MigrationStats stats)
{
    Log.Information("--- Step 7: Migrating Question Banks ---");
    const string query = """
        SELECT PaperID, PaperTitle, Description, CreatedDT
        FROM tbl_QuestionPaper ORDER BY PaperID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var slugs = new HashSet<string>();

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var title = TryGetString(reader, 1) ?? $"Question Bank {v1Id}";
        var description = TryGetString(reader, 2) ?? "";
        var createdDt = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3);
        var slug = UniqueSlug(Slugify(title), slugs);

        var bankId = Guid.CreateVersion7();
        questionBankMap[v1Id] = bankId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO question_banks ("Id", "Name", "Slug", "Description",
                    "IsActive", "SortOrder", "CreatedAt", "IsDeleted")
                VALUES (@id, @name, @slug, @desc, true, @sort, @now, false)
                """,
                ("@id", bankId), ("@name", title), ("@slug", slug), ("@desc", description),
                ("@sort", v1Id),
                ("@now", createdDt.HasValue
                    ? new DateTimeOffset(createdDt.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.QuestionBanks = count;
    Log.Information("  Question Banks: {Count} migrated", count);
}

// ============================================================
// Step 8: Questions + Options
// ============================================================
static async Task MigrateQuestions(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    SqlConnection v1ForLookup, Dictionary<int, Guid> questionBankMap,
    Dictionary<int, Guid> questionMap, Dictionary<int, Guid> optionMap, MigrationStats stats)
{
    Log.Information("--- Step 8: Migrating Questions + Options ---");

    // Pre-load question-to-paper mapping to assign a QuestionBankId
    var qToBankMap = new Dictionary<int, int>();
    {
        const string linkQ = "SELECT QuestionID, PaperID FROM tbl_QuestionPaperDetail WHERE QuestionID IS NOT NULL AND PaperID IS NOT NULL";
        await using var linkCmd = new SqlCommand(linkQ, v1ForLookup);
        linkCmd.CommandTimeout = 120;
        await using var lr = await linkCmd.ExecuteReaderAsync();
        while (await lr.ReadAsync())
        {
            var qId = lr.GetInt32(0);
            var pId = lr.GetInt32(1);
            qToBankMap.TryAdd(qId, pId); // first paper wins
        }
    }

    // Ensure a default bank for orphan questions
    Guid defaultBankId;
    var existingDefault = await V2ScalarAsync<Guid?>(v2,
        "SELECT \"Id\" FROM question_banks WHERE \"Slug\" = 'uncategorized'");
    if (existingDefault.HasValue) { defaultBankId = existingDefault.Value; }
    else
    {
        defaultBankId = Guid.CreateVersion7();
        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO question_banks ("Id", "Name", "Slug", "Description",
                    "IsActive", "SortOrder", "CreatedAt", "IsDeleted")
                VALUES (@id, 'Uncategorized', 'uncategorized', 'Questions not assigned to a specific bank',
                    true, 99999, @now, false)
                """, ("@id", defaultBankId), ("@now", DateTimeOffset.UtcNow));
        }
    }

    const string qQuery = """
        SELECT q.Question_Id, q.Question, q.AnsExplain, q.Tags, q.DifficultyLevel,
               q.Section_Fid, q.Course_Fid, q.CategoryID, q.CreatedBy
        FROM tbl_Question q ORDER BY q.Question_Id
        """;

    await using var qCmd = new SqlCommand(qQuery, v1);
    qCmd.CommandTimeout = 120;
    await using var qReader = await qCmd.ExecuteReaderAsync();
    var qCount = 0;

    while (await qReader.ReadAsync())
    {
        var v1Id = qReader.GetInt32(0);
        var stem = TryGetString(qReader, 1) ?? "";
        var explanation = TryGetString(qReader, 2) ?? "";
        var tags = TryGetString(qReader, 3);
        var difficulty = qReader.IsDBNull(4) ? 1 : qReader.GetInt32(4);
        var diffStr = difficulty switch { 2 => "Medium", 3 => "Hard", _ => "Easy" };

        var questionId = Guid.CreateVersion7();
        questionMap[v1Id] = questionId;

        // Resolve QuestionBankId: use mapped paper, or default bank
        Guid bankId = defaultBankId;
        if (qToBankMap.TryGetValue(v1Id, out var paperId) &&
            questionBankMap.TryGetValue(paperId, out var mappedBankId))
            bankId = mappedBankId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO questions ("Id", "Stem", "Explanation", "Difficulty",
                    "IsApproved", "IsActive", "SortOrder", "QuestionBankId",
                    "CreatedAt", "IsDeleted")
                VALUES (@id, @stem, @explain, @diff, true, true, @sort, @bid, @now, false)
                """,
                ("@id", questionId), ("@stem", stem), ("@explain", explanation),
                ("@diff", diffStr), ("@sort", v1Id), ("@bid", bankId),
                ("@now", DateTimeOffset.UtcNow));

            if (!string.IsNullOrWhiteSpace(tags))
            {
                foreach (var tag in tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (tag.Length > 100) continue;
                    await V2ExecuteAsync(v2, """
                        INSERT INTO question_tags ("QuestionId", "Tag")
                        VALUES (@qid, @tag) ON CONFLICT DO NOTHING
                        """, ("@qid", questionId), ("@tag", tag));
                }
            }
        }
        qCount++;
    }
    await qReader.CloseAsync();
    Log.Information("  Questions: {Count} migrated. Now migrating options...", qCount);

    // --- Options ---
    const string oQuery = """
        SELECT o.ID, o.Question_Id, o.OptionText, o.IsCorrect
        FROM tbl_Options o WHERE o.Question_Id IS NOT NULL
        ORDER BY o.Question_Id, o.ID
        """;

    await using var oCmd = new SqlCommand(oQuery, v1);
    oCmd.CommandTimeout = 180;
    await using var oReader = await oCmd.ExecuteReaderAsync();
    var oCount = 0;
    var lastQId = -1;
    var labelIdx = 0;
    string[] labels = ["A", "B", "C", "D", "E", "F"];

    while (await oReader.ReadAsync())
    {
        var optId = oReader.GetInt32(0);
        var qId = oReader.GetInt32(1);
        var text = TryGetString(oReader, 2) ?? "";
        var isCorrect = !oReader.IsDBNull(3) && oReader.GetBoolean(3);

        if (!questionMap.TryGetValue(qId, out var v2QuestionId)) continue;

        if (qId != lastQId) { lastQId = qId; labelIdx = 0; }
        var label = labelIdx < labels.Length ? labels[labelIdx] : $"O{labelIdx + 1}";
        labelIdx++;

        var v2OptId = Guid.CreateVersion7();
        optionMap[optId] = v2OptId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO question_options ("Id", "Label", "Text", "IsCorrect",
                    "SortOrder", "QuestionId")
                VALUES (@id, @label, @text, @correct, @sort, @qid)
                """,
                ("@id", v2OptId), ("@label", label), ("@text", text),
                ("@correct", isCorrect), ("@sort", labelIdx), ("@qid", v2QuestionId));
        }
        oCount++;
    }
    stats.Questions = qCount;
    stats.Options = oCount;
    Log.Information("  Options: {Count} migrated", oCount);
}

// ============================================================
// Step 9: Exams + Exam-Question Links
// ============================================================
static async Task MigrateExams(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> questionBankMap, Dictionary<int, Guid> questionMap,
    Dictionary<int, Guid> examMap, MigrationStats stats)
{
    Log.Information("--- Step 9: Migrating Exams ---");
    const string query = """
        SELECT PaperID, PaperTitle, Marks, PassPer, Time, DifficultyLevel,
               Description, Tags, CreatedDT, MockTestType
        FROM tbl_QuestionPaper ORDER BY PaperID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var slugs = new HashSet<string>();

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var title = TryGetString(reader, 1) ?? $"Exam {v1Id}";
        var passPer = reader.IsDBNull(3) ? 50 : reader.GetInt32(3);
        var time = reader.IsDBNull(4) ? (int?)null : reader.GetInt32(4);
        var mockTestType = reader.IsDBNull(9) ? 0 : reader.GetInt32(9);

        var slug = UniqueSlug(Slugify(title) + "-exam", slugs);
        var examType = mockTestType switch { 1 => "Mock", 2 => "ChapterTest", _ => "Practice" };
        Guid? bankId = questionBankMap.TryGetValue(v1Id, out var bid) ? bid : null;

        var examId = Guid.CreateVersion7();
        examMap[v1Id] = examId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO exams ("Id", "Title", "Slug", "Description", "TotalQuestions",
                    "TimeLimitMinutes", "PassingPercentage", "ShuffleQuestions",
                    "ShuffleOptions", "ShowAnswersAfterSubmission", "ShowExplanations",
                    "MaxAttempts", "Status", "Type", "QuestionBankId",
                    "IsFeatured", "SortOrder", "CreatedAt", "IsDeleted")
                VALUES (@id, @title, @slug, '', 0,
                    @time, @pass, true, true, true, true,
                    0, 'Published', @type, @bid,
                    false, @sort, @now, false)
                """,
                ("@id", examId), ("@title", title), ("@slug", slug),
                ("@time", (object?)(time > 0 ? time : null) ?? DBNull.Value),
                ("@pass", passPer), ("@type", examType),
                ("@bid", (object?)bankId ?? DBNull.Value),
                ("@sort", v1Id), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    await reader.CloseAsync();
    Log.Information("  Exams: {Count} migrated. Linking questions...", count);

    // --- Exam-Question Links ---
    const string linkQuery = """
        SELECT d.PaperID, d.QuestionID FROM tbl_QuestionPaperDetail d
        WHERE d.PaperID IS NOT NULL AND d.QuestionID IS NOT NULL
        ORDER BY d.PaperID, d.ID
        """;

    await using var linkCmd = new SqlCommand(linkQuery, v1);
    linkCmd.CommandTimeout = 60;
    await using var linkReader = await linkCmd.ExecuteReaderAsync();
    var linkCount = 0;
    var lastPaperId = -1;
    var sortOrder = 0;

    while (await linkReader.ReadAsync())
    {
        var paperId = linkReader.GetInt32(0);
        var questionId = linkReader.GetInt32(1);

        if (!examMap.TryGetValue(paperId, out var v2ExamId) ||
            !questionMap.TryGetValue(questionId, out var v2QuestionId)) continue;

        if (paperId != lastPaperId) { lastPaperId = paperId; sortOrder = 0; }
        sortOrder++;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO exam_questions ("Id", "ExamId", "QuestionId", "SortOrder")
                VALUES (@id, @eid, @qid, @sort)
                """,
                ("@id", Guid.CreateVersion7()), ("@eid", v2ExamId),
                ("@qid", v2QuestionId), ("@sort", sortOrder));
        }
        linkCount++;
    }

    if (!dryRun)
    {
        await V2ExecuteAsync(v2, """
            UPDATE exams SET "TotalQuestions" = sub.cnt
            FROM (SELECT "ExamId", COUNT(*) as cnt FROM exam_questions GROUP BY "ExamId") sub
            WHERE exams."Id" = sub."ExamId"
            """);
    }

    stats.Exams = count;
    stats.ExamQuestions = linkCount;
    Log.Information("  Exam-Question Links: {Count}", linkCount);
}

// ============================================================
// Step 10: Subscription Plans
// ============================================================
static async Task MigratePackages(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> planMap, MigrationStats stats)
{
    Log.Information("--- Step 10: Migrating Packages -> Subscription Plans ---");
    const string query = """
        SELECT p.PackageID, p.PackageName, p.PackageDescription, p.PackagePrice,
               p.Duration, p.IsActive, p.SortID
        FROM tbl_Package p ORDER BY p.SortID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var slugs = new HashSet<string>();

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = TryGetString(reader, 1) ?? $"Plan {v1Id}";
        var description = TryGetString(reader, 2) ?? "";
        var price = reader.IsDBNull(3) ? 0m : reader.GetDecimal(3);
        var duration = reader.IsDBNull(4) ? 0 : reader.GetInt32(4);
        var isActive = reader.IsDBNull(5) || reader.GetBoolean(5);
        var sortId = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);

        var slug = UniqueSlug(Slugify(name), slugs);
        var durationDays = duration > 0 ? duration * 30 : 0;
        var planId = Guid.CreateVersion7();
        planMap[v1Id] = planId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO subscription_plans ("Id", "Name", "Slug", "Description",
                    "PricePkr", "DurationDays", "Interval", "IsAllAccess",
                    "IsActive", "IsFeatured", "SortOrder", "CreatedAt", "IsDeleted")
                VALUES (@id, @name, @slug, @desc,
                    @price, @dur, @interval, false,
                    @active, false, @sort, @now, false)
                """,
                ("@id", planId), ("@name", name), ("@slug", slug), ("@desc", description),
                ("@price", price), ("@dur", durationDays),
                ("@interval", durationDays == 0 ? "OneTime" : "Monthly"),
                ("@active", isActive), ("@sort", sortId), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Packages = count;
    Log.Information("  Subscription Plans: {Count} migrated", count);
}

// ============================================================
// Step 11: Enrollments
// ============================================================
static async Task MigrateEnrollments(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> planMap, MigrationStats stats)
{
    Log.Information("--- Step 11: Migrating Enrollments ---");
    const string query = """
        SELECT e.Enrollment_Id, e.StudentFid, e.PackageId, e.Enrollment_Date,
               e.Enrollment_EndDate, e.Enrollment_Status, e.Enrollment_Price, e.IsExpired
        FROM tbl_EnrollmentMaster e
        WHERE e.StudentFid IS NOT NULL AND e.PackageId IS NOT NULL
        ORDER BY e.Enrollment_Date
        """;

    await using var cmd = new SqlCommand(query, v1);
    cmd.CommandTimeout = 180;
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var studentFid = TryGetString(reader, 1);
        var packageId = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
        var enrollDate = reader.GetDateTime(3);
        var endDate = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4);
        var statusStr = TryGetString(reader, 5) ?? "Active";
        var price = reader.IsDBNull(6) ? 0m : reader.GetDecimal(6);
        var isExpired = !reader.IsDBNull(7) && reader.GetBoolean(7);

        if (studentFid is null || packageId is null ||
            !userMap.TryGetValue(studentFid, out var v2StudentId) ||
            !planMap.TryGetValue(packageId.Value, out var v2PlanId))
        { skipped++; continue; }

        var status = isExpired ? "Expired"
            : statusStr.Contains("cancel", StringComparison.OrdinalIgnoreCase) ? "Cancelled"
            : "Active";

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO student_enrollments ("Id", "StudentId", "PlanId",
                    "StartDate", "ExpiresAt", "Status", "AmountPaid", "Currency", "CreatedAt")
                VALUES (@id, @sid, @pid, @start, @end, @status, @amt, 'PKR', @start)
                """,
                ("@id", Guid.CreateVersion7()), ("@sid", v2StudentId), ("@pid", v2PlanId),
                ("@start", new DateTimeOffset(enrollDate, TimeSpan.Zero)),
                ("@end", endDate.HasValue
                    ? (object)new DateTimeOffset(endDate.Value, TimeSpan.Zero)
                    : DBNull.Value),
                ("@status", status), ("@amt", price));
        }
        count++;
    }
    stats.Enrollments = count;
    Log.Information("  Enrollments: {Count} migrated, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 12: Coupons
// ============================================================
static async Task MigrateCoupons(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<int, Guid> couponMap, MigrationStats stats)
{
    Log.Information("--- Step 12: Migrating Coupons ---");
    const string query = """
        SELECT c.Id, c.CouponName, c.CouponSecret, c.Type, c.Amount, c.DiscountPer,
               c.NoOfUses, c.RemUses, c.ExpiryDate, c.IsActive, c.CreatedDate
        FROM tbl_Coupon c ORDER BY c.Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var name = TryGetString(reader, 1) ?? $"COUPON{v1Id}";
        var code = TryGetString(reader, 2) ?? name;
        var type = TryGetString(reader, 3);
        var amount = reader.IsDBNull(4) ? 0m : reader.GetDecimal(4);
        var discountPer = reader.IsDBNull(5) ? 0m : reader.GetDecimal(5);
        var maxUses = reader.IsDBNull(6) ? 0 : reader.GetInt32(6);
        var remUses = reader.IsDBNull(7) ? 0 : reader.GetInt32(7);
        var expiryDate = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8);
        var isActive = reader.GetBoolean(9);
        var createdDate = reader.IsDBNull(10) ? (DateTime?)null : reader.GetDateTime(10);

        var couponType = type == "per" || discountPer > 0 ? "Percentage" : "FixedAmount";
        var value = couponType == "Percentage" ? discountPer : amount;
        var currentUsages = Math.Max(0, maxUses - remUses);

        var couponId = Guid.CreateVersion7();
        couponMap[v1Id] = couponId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO coupons ("Id", "Code", "Description", "Type", "Value",
                    "MaxUsages", "CurrentUsages", "ValidUntil",
                    "IsActive", "CreatedAt", "IsDeleted")
                VALUES (@id, @code, @desc, @type, @val,
                    @max, @cur, @exp, @active, @now, false)
                """,
                ("@id", couponId), ("@code", code.ToUpperInvariant()),
                ("@desc", name), ("@type", couponType), ("@val", value),
                ("@max", maxUses), ("@cur", currentUsages),
                ("@exp", expiryDate.HasValue
                    ? (object)new DateTimeOffset(expiryDate.Value, TimeSpan.Zero)
                    : DBNull.Value),
                ("@active", isActive),
                ("@now", createdDate.HasValue
                    ? new DateTimeOffset(createdDate.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Coupons = count;
    Log.Information("  Coupons: {Count} migrated", count);
}

// ============================================================
// Step 13: Blog Posts
// ============================================================
static async Task MigrateBlogPosts(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, MigrationStats stats)
{
    Log.Information("--- Step 13: Migrating Blog Posts ---");
    const string query = """
        SELECT b.Id, b.Title, b.Slug, b.Description, b.BlogContent,
               b.Author, b.PublishedDate, b.IsPublished, b.Category, b.Tags,
               b.FeaturedImage, b.ViewCount, b.CreatedBy
        FROM tbl_BlogPost b ORDER BY b.Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;
    var slugs = new HashSet<string>();

    while (await reader.ReadAsync())
    {
        var title = TryGetString(reader, 1) ?? "Untitled";
        var origSlug = TryGetString(reader, 2);
        var excerpt = TryGetString(reader, 3) ?? "";
        var body = TryGetString(reader, 4) ?? "";
        var author = TryGetString(reader, 5) ?? "Admin";
        var publishedDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6);
        var isPublished = !reader.IsDBNull(7) && reader.GetBoolean(7);
        var tags = TryGetString(reader, 9) ?? "";
        var featuredImage = TryGetString(reader, 10);
        var createdBy = TryGetString(reader, 12);

        var slug = UniqueSlug(origSlug ?? Slugify(title), slugs);
        Guid? authorId = null;
        if (createdBy != null && userMap.TryGetValue(createdBy, out var authId))
            authorId = authId;

        // AuthorId is NOT NULL — skip if we can't resolve the author
        if (authorId is null)
        {
            // Use first admin user as fallback
            authorId = userMap.Values.FirstOrDefault();
            if (authorId == Guid.Empty) { skipped++; continue; }
        }

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO blog_posts ("Id", "Title", "Slug", "Excerpt", "Body",
                    "FeaturedImageUrl", "MetaDescription", "Status",
                    "AuthorId", "AuthorName", "PublishedAt", "Tags", "CreatedAt")
                VALUES (@id, @title, @slug, @excerpt, @body,
                    @img, @meta, @status, @aid, @aname, @pub, @tags, @now)
                """,
                ("@id", Guid.CreateVersion7()), ("@title", title), ("@slug", slug),
                ("@excerpt", excerpt.Length > 1000 ? excerpt[..1000] : excerpt),
                ("@body", body),
                ("@img", (object?)featuredImage ?? DBNull.Value),
                ("@meta", excerpt.Length > 500 ? excerpt[..500] : excerpt),
                ("@status", isPublished ? "Published" : "Draft"),
                ("@aid", authorId.Value), ("@aname", author),
                ("@pub", publishedDate.HasValue
                    ? (object)new DateTimeOffset(publishedDate.Value, TimeSpan.Zero)
                    : DBNull.Value),
                ("@tags", tags), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.BlogPosts = count;
    Log.Information("  Blog Posts: {Count} migrated", count);
}

// ============================================================
// Step 14: Support Tickets + Replies
// ============================================================
static async Task MigrateTickets(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> ticketMap, MigrationStats stats)
{
    Log.Information("--- Step 14: Migrating Tickets ---");
    const string query = """
        SELECT t.Ticket_ID, t.Subject, t.Body, t.Status, t.CreatedBy, t.IssuedTo, t.CreatedDT
        FROM tbl_Ticket t ORDER BY t.Ticket_ID
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var tCount = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var subject = TryGetString(reader, 1) ?? "No Subject";
        var body = TryGetString(reader, 2) ?? "";
        var status = TryGetString(reader, 3) ?? "Open";
        var createdBy = TryGetString(reader, 4);
        var createdDt = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6);

        Guid? studentId = null;
        if (createdBy != null && userMap.TryGetValue(createdBy, out var sId))
            studentId = sId;

        // StudentId is NOT NULL — skip if we can't resolve
        if (studentId is null) continue;

        var v2Status = status.ToLowerInvariant() switch
        {
            "closed" => "Closed", "resolved" => "Resolved",
            "pending" => "InProgress", _ => "Open"
        };

        var ticketId = Guid.CreateVersion7();
        ticketMap[v1Id] = ticketId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO support_tickets ("Id", "StudentId", "Subject", "Status",
                    "Priority", "Category", "CreatedAt")
                VALUES (@id, @sid, @subj, @status, 'Normal', 'General', @now)
                """,
                ("@id", ticketId), ("@sid", studentId.Value),
                ("@subj", subject), ("@status", v2Status),
                ("@now", createdDt.HasValue
                    ? new DateTimeOffset(createdDt.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow));

            if (!string.IsNullOrWhiteSpace(body))
            {
                await V2ExecuteAsync(v2, """
                    INSERT INTO ticket_messages ("Id", "TicketId", "SenderId", "Body",
                        "IsStaff", "SentAt")
                    VALUES (@id, @tid, @sid, @body, false, @now)
                    """,
                    ("@id", Guid.CreateVersion7()), ("@tid", ticketId),
                    ("@sid", studentId.Value),
                    ("@body", body),
                    ("@now", createdDt.HasValue
                        ? new DateTimeOffset(createdDt.Value, TimeSpan.Zero)
                        : DateTimeOffset.UtcNow));
            }
        }
        tCount++;
    }
    await reader.CloseAsync();

    // Replies
    const string replyQuery = """
        SELECT r.ID, r.Ticket_ID, r.ReplyBody, r.SendBy, r.SendDT
        FROM tbl_TicketReply r WHERE r.Ticket_ID IS NOT NULL ORDER BY r.Ticket_ID, r.ID
        """;

    await using var replyCmd = new SqlCommand(replyQuery, v1);
    await using var replyReader = await replyCmd.ExecuteReaderAsync();
    var rCount = 0;

    while (await replyReader.ReadAsync())
    {
        var ticketFid = replyReader.GetInt32(1);
        var replyBody = TryGetString(replyReader, 2) ?? "";
        var sendBy = TryGetString(replyReader, 3);
        var sentDt = replyReader.IsDBNull(4) ? (DateTime?)null : replyReader.GetDateTime(4);

        if (!ticketMap.TryGetValue(ticketFid, out var v2TicketId)) continue;

        Guid? senderId = null;
        if (sendBy != null && userMap.TryGetValue(sendBy, out var sendId))
            senderId = sendId;

        // SenderId is NOT NULL — skip if we can't resolve
        if (senderId is null) continue;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO ticket_messages ("Id", "TicketId", "SenderId", "Body",
                    "IsStaff", "SentAt")
                VALUES (@id, @tid, @sid, @body, false, @now)
                """,
                ("@id", Guid.CreateVersion7()), ("@tid", v2TicketId),
                ("@sid", senderId.Value),
                ("@body", replyBody),
                ("@now", sentDt.HasValue
                    ? new DateTimeOffset(sentDt.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow));
        }
        rCount++;
    }
    stats.Tickets = tCount;
    stats.TicketReplies = rCount;
    Log.Information("  Tickets: {Count}, Replies: {Replies}", tCount, rCount);
}

// ============================================================
// Step 15: Course Progress
// ============================================================
static async Task MigrateProgress(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> lectureMap,
    Dictionary<int, Guid> courseMap, MigrationStats stats)
{
    Log.Information("--- Step 15: Migrating Course Progress ---");
    const string query = """
        SELECT p.Student_Fid, v.Course_Fid, COUNT(*) as TotalVids,
               SUM(CASE WHEN p.isCompleted = 1 THEN 1 ELSE 0 END) as CompletedVids,
               SUM(ISNULL(p.ScreenTime, 0)) as TotalTime,
               MAX(p.LastOpenDT) as LastAccess
        FROM tbl_Progress p
        INNER JOIN tbl_Video v ON p.Video_Fid = v.Video_Id
        WHERE p.Student_Fid IS NOT NULL AND v.Course_Fid IS NOT NULL
        GROUP BY p.Student_Fid, v.Course_Fid
        ORDER BY p.Student_Fid, v.Course_Fid
        """;

    await using var cmd = new SqlCommand(query, v1);
    cmd.CommandTimeout = 300;
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;
    var skipped = 0;

    while (await reader.ReadAsync())
    {
        var studentFid = reader.GetString(0).Trim();
        var courseFid = reader.GetInt32(1);
        var totalVids = reader.GetInt32(2);
        var completedVids = reader.GetInt32(3);
        var totalTime = reader.GetInt32(4);
        var lastAccess = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5);

        if (!userMap.TryGetValue(studentFid, out var v2StudentId) ||
            !courseMap.TryGetValue(courseFid, out var v2CourseId))
        { skipped++; continue; }

        var pct = totalVids > 0 ? Math.Round((decimal)completedVids / totalVids * 100, 2) : 0m;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO course_progress ("Id", "StudentId", "CourseId",
                    "TotalLectures", "CompletedLectures", "PercentComplete",
                    "LastAccessedAt", "TotalTimeSeconds", "IsCompleted",
                    "LastPositionSeconds", "CreatedAt")
                VALUES (@id, @sid, @cid, @total, @done, @pct,
                    @last, @time, @comp, 0, @now)
                ON CONFLICT DO NOTHING
                """,
                ("@id", Guid.CreateVersion7()), ("@sid", v2StudentId), ("@cid", v2CourseId),
                ("@total", totalVids), ("@done", completedVids), ("@pct", pct),
                ("@last", lastAccess.HasValue
                    ? new DateTimeOffset(lastAccess.Value, TimeSpan.Zero)
                    : DateTimeOffset.UtcNow),
                ("@time", totalTime), ("@comp", pct >= 100), ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Progress = count;
    Log.Information("  Course Progress: {Count} records, {Skipped} skipped", count, skipped);
}

// ============================================================
// Step 16: Exam Results — BATCHED for ~1M answers
// ============================================================
static async Task MigrateResults(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> examMap,
    Dictionary<int, Guid> questionMap, Dictionary<int, Guid> optionMap,
    Dictionary<int, Guid> resultMap, int batchSize, MigrationStats stats)
{
    Log.Information("--- Step 16: Migrating Exam Results (batched) ---");

    // Attempts
    const string masterQuery = """
        SELECT r.ID, r.StudentID, r.QuestionPaperID, r.ObtainedMarks, r.TotalMarks,
               r.Mode, r.TimeElapsed, r.TimeGiven, r.Datetime
        FROM tbl_ResultMaster r
        WHERE r.StudentID IS NOT NULL AND r.QuestionPaperID IS NOT NULL
        ORDER BY r.ID
        """;

    await using var mCmd = new SqlCommand(masterQuery, v1);
    mCmd.CommandTimeout = 300;
    await using var mReader = await mCmd.ExecuteReaderAsync();
    var attemptCount = 0;
    var attemptSkipped = 0;

    while (await mReader.ReadAsync())
    {
        var v1Id = mReader.GetInt32(0);
        var studentId = TryGetString(mReader, 1);
        var paperId = mReader.IsDBNull(2) ? (int?)null : mReader.GetInt32(2);
        var obtained = mReader.IsDBNull(3) ? 0 : mReader.GetInt32(3);
        var total = mReader.IsDBNull(4) ? 0 : mReader.GetInt32(4);
        var timeElapsed = mReader.IsDBNull(6) ? 0 : mReader.GetInt32(6);
        var dateTime = mReader.IsDBNull(8) ? (DateTime?)null : mReader.GetDateTime(8);

        if (studentId is null || paperId is null ||
            !userMap.TryGetValue(studentId, out var v2StudentId) ||
            !examMap.TryGetValue(paperId.Value, out var v2ExamId))
        { attemptSkipped++; continue; }

        var scorePct = total > 0 ? Math.Round((decimal)obtained / total * 100, 2) : 0m;
        var attemptId = Guid.CreateVersion7();
        resultMap[v1Id] = attemptId;

        if (!dryRun)
        {
            var startTime = dateTime.HasValue
                ? new DateTimeOffset(dateTime.Value, TimeSpan.Zero)
                : DateTimeOffset.UtcNow;

            await V2ExecuteAsync(v2, """
                INSERT INTO exam_attempts ("Id", "ExamId", "StudentId",
                    "StartedAt", "SubmittedAt", "TimeSpentSeconds",
                    "CorrectCount", "IncorrectCount", "SkippedCount", "TotalQuestions",
                    "ScorePercentage", "Passed", "Status", "AttemptNumber", "CreatedAt")
                VALUES (@id, @eid, @sid, @start, @sub, @time,
                    @correct, @wrong, 0, @total,
                    @pct, @passed, 'Submitted', 1, @start)
                """,
                ("@id", attemptId), ("@eid", v2ExamId), ("@sid", v2StudentId),
                ("@start", startTime),
                ("@sub", startTime.AddSeconds(timeElapsed)),
                ("@time", timeElapsed),
                ("@correct", obtained), ("@wrong", total - obtained),
                ("@total", total), ("@pct", scorePct), ("@passed", scorePct >= 50));
        }
        attemptCount++;
    }
    await mReader.CloseAsync();
    Log.Information("  Exam Attempts: {Count} migrated, {Skipped} skipped", attemptCount, attemptSkipped);

    // Answers — BATCHED with COPY for performance
    Log.Information("  Migrating ~1M attempt answers in batches of {BatchSize}...", batchSize);

    const string detailQuery = """
        SELECT d.ID, d.ResultID, d.QuestionID, d.Answer, d.IsTrue, d.TimeSpent, d.IsMarked
        FROM tbl_ResultDetail d
        WHERE d.ResultID IS NOT NULL AND d.QuestionID IS NOT NULL
        ORDER BY d.ResultID, d.ID
        """;

    await using var dCmd = new SqlCommand(detailQuery, v1);
    dCmd.CommandTimeout = 600;
    await using var dReader = await dCmd.ExecuteReaderAsync();
    var answerCount = 0;
    var answerSkipped = 0;
    var batch = new List<(Guid id, Guid attemptId, Guid questionId, Guid? optionId,
        bool isCorrect, int timeSpent, bool isFlagged)>();

    while (await dReader.ReadAsync())
    {
        var resultId = dReader.GetInt32(1);
        var questionId = dReader.GetInt32(2);
        var answer = TryGetString(dReader, 3);
        var isTrue = !dReader.IsDBNull(4) && dReader.GetBoolean(4);
        var timeSpent = dReader.IsDBNull(5) ? 0 : dReader.GetInt32(5);
        var isMarked = !dReader.IsDBNull(6) && dReader.GetBoolean(6);

        if (!resultMap.TryGetValue(resultId, out var v2AttemptId) ||
            !questionMap.TryGetValue(questionId, out var v2QuestionId))
        { answerSkipped++; continue; }

        Guid? selectedOptionId = null;
        if (!string.IsNullOrEmpty(answer) && int.TryParse(answer, out var ansOpt) &&
            optionMap.TryGetValue(ansOpt, out var resolvedOid))
            selectedOptionId = resolvedOid;

        batch.Add((Guid.CreateVersion7(), v2AttemptId, v2QuestionId,
            selectedOptionId, isTrue, timeSpent, isMarked));

        if (batch.Count >= batchSize)
        {
            if (!dryRun) await FlushAnswerBatch(v2, batch);
            answerCount += batch.Count;
            batch.Clear();
            if (answerCount % 50000 == 0)
                Log.Information("    ... {Count} answers processed", answerCount);
        }
    }
    if (batch.Count > 0)
    {
        if (!dryRun) await FlushAnswerBatch(v2, batch);
        answerCount += batch.Count;
    }

    stats.ExamAttempts = attemptCount;
    stats.AttemptAnswers = answerCount;
    Log.Information("  Attempt Answers: {Count} migrated, {Skipped} skipped", answerCount, answerSkipped);
}

static async Task FlushAnswerBatch(NpgsqlConnection v2,
    List<(Guid id, Guid attemptId, Guid questionId, Guid? optionId,
        bool isCorrect, int timeSpent, bool isFlagged)> batch)
{
    await using var writer = await v2.BeginBinaryImportAsync("""
        COPY attempt_answers ("Id", "ExamAttemptId", "QuestionId", "SelectedOptionId",
            "IsCorrect", "TimeSpentSeconds", "IsFlagged", "AnsweredAt")
        FROM STDIN (FORMAT BINARY)
        """);

    foreach (var row in batch)
    {
        await writer.StartRowAsync();
        await writer.WriteAsync(row.id, NpgsqlDbType.Uuid);
        await writer.WriteAsync(row.attemptId, NpgsqlDbType.Uuid);
        await writer.WriteAsync(row.questionId, NpgsqlDbType.Uuid);
        if (row.optionId.HasValue)
            await writer.WriteAsync(row.optionId.Value, NpgsqlDbType.Uuid);
        else
            await writer.WriteNullAsync();
        await writer.WriteAsync(row.isCorrect, NpgsqlDbType.Boolean);
        await writer.WriteAsync(row.timeSpent, NpgsqlDbType.Integer);
        await writer.WriteAsync(row.isFlagged, NpgsqlDbType.Boolean);
        await writer.WriteAsync(DateTimeOffset.UtcNow, NpgsqlDbType.TimestampTz);
    }
    await writer.CompleteAsync();
}

// ============================================================
// Step 17: Ambassadors
// ============================================================
static async Task MigrateAmbassadors(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    Dictionary<string, Guid> userMap, Dictionary<int, Guid> ambassadorMap, MigrationStats stats)
{
    Log.Information("--- Step 17: Migrating Ambassadors ---");
    const string query = """
        SELECT a.Id, a.UserId, a.ReferralCode, a.Status, a.Tier, a.CreatedAt
        FROM tbl_Ambassador a ORDER BY a.Id
        """;

    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;

    while (await reader.ReadAsync())
    {
        var v1Id = reader.GetInt32(0);
        var userId = reader.GetString(1).Trim();
        var refCode = reader.GetString(2).Trim();
        var status = reader.GetString(3).Trim();
        var createdAt = reader.GetDateTime(5);

        if (!userMap.TryGetValue(userId, out var v2UserId)) continue;

        var v2Status = status is "Active" or "Approved" ? "Active" : "Disabled";
        ambassadorMap[v1Id] = v2UserId;

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO referral_codes ("Id", "AmbassadorUserId", "Code",
                    "CommissionPercentage", "Status", "TotalClicks", "TotalConversions",
                    "CreatedAt")
                VALUES (@id, @uid, @code, 10, @status, 0, 0, @now)
                ON CONFLICT DO NOTHING
                """,
                ("@id", Guid.CreateVersion7()), ("@uid", v2UserId),
                ("@code", refCode.ToUpperInvariant()), ("@status", v2Status),
                ("@now", new DateTimeOffset(createdAt, TimeSpan.Zero)));
        }
        count++;
    }
    stats.Ambassadors = count;
    Log.Information("  Ambassadors: {Count} migrated", count);
}

// ============================================================
// Step 18: Settings -> Feature Flags
// ============================================================
static async Task MigrateSettings(SqlConnection v1, NpgsqlConnection v2, bool dryRun,
    MigrationStats stats)
{
    Log.Information("--- Step 18: Migrating Settings -> Feature Flags ---");
    const string query = "SELECT Name, Value FROM tbl_Settings ORDER BY ID";
    await using var cmd = new SqlCommand(query, v1);
    await using var reader = await cmd.ExecuteReaderAsync();
    var count = 0;

    while (await reader.ReadAsync())
    {
        var name = TryGetString(reader, 0);
        var value = TryGetString(reader, 1);
        if (string.IsNullOrWhiteSpace(name)) continue;

        var key = Slugify(name).Replace("-", "_");
        if (key.Length > 200) key = key[..200];

        if (!dryRun)
        {
            await V2ExecuteAsync(v2, """
                INSERT INTO feature_flags ("Id", "Key", "Description", "IsEnabled", "CreatedAt")
                VALUES (@id, @key, @desc, true, @now)
                ON CONFLICT DO NOTHING
                """,
                ("@id", Guid.CreateVersion7()), ("@key", key),
                ("@desc", $"Migrated from V1: {name} = {value}"),
                ("@now", DateTimeOffset.UtcNow));
        }
        count++;
    }
    stats.Settings = count;
    Log.Information("  Settings/Feature Flags: {Count} migrated", count);
}

// ============================================================
// Helpers
// ============================================================
static string Slugify(string text)
{
    if (string.IsNullOrWhiteSpace(text)) return "untitled";
    var slug = text.ToLowerInvariant().Trim();
    slug = Regex.Replace(slug, @"[''""]+", "");
    slug = Regex.Replace(slug, @"[&]+", "and");
    slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
    slug = Regex.Replace(slug, @"[\s-]+", "-");
    slug = slug.Trim('-');
    return string.IsNullOrEmpty(slug) ? "untitled" : slug;
}

static string UniqueSlug(string slug, HashSet<string> existing)
{
    if (existing.Add(slug)) return slug;
    for (var i = 2; i < 10000; i++)
    {
        var candidate = $"{slug}-{i}";
        if (existing.Add(candidate)) return candidate;
    }
    var fallback = $"{slug}-{Guid.NewGuid():N}"[..50];
    existing.Add(fallback);
    return fallback;
}

static string? TryGetString(SqlDataReader reader, int ordinal)
    => reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

static async Task<T?> V2ScalarAsync<T>(NpgsqlConnection conn, string sql,
    params (string name, object value)[] parameters)
{
    await using var cmd = new NpgsqlCommand(sql, conn);
    foreach (var (name, value) in parameters)
        cmd.Parameters.AddWithValue(name, value);
    var result = await cmd.ExecuteScalarAsync();
    if (result is null or DBNull) return default;
    return (T)result;
}

static async Task V2ExecuteAsync(NpgsqlConnection conn, string sql,
    params (string name, object value)[] parameters)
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
    var parts = cs.Split(';');
    return string.Join(";", parts.Select(p =>
        p.TrimStart().StartsWith("Password", StringComparison.OrdinalIgnoreCase) ||
        p.TrimStart().StartsWith("Pwd", StringComparison.OrdinalIgnoreCase)
            ? "Password=***" : p));
}

// ============================================================
// Stats
// ============================================================
sealed class MigrationStats
{
    public int Roles, Users, UsersSkipped, UserRoles, Courses, Sections, Lectures;
    public int QuestionBanks, Questions, Options, Exams, ExamQuestions, Packages;
    public int Enrollments, Coupons, BlogPosts, Tickets, TicketReplies;
    public int Progress, ExamAttempts, AttemptAnswers, Ambassadors, Settings;

    public void Print()
    {
        Log.Information("=== Migration Summary ===");
        Log.Information("  Roles:            {V}", Roles);
        Log.Information("  Users:            {V} ({S} skipped)", Users, UsersSkipped);
        Log.Information("  User-Roles:       {V}", UserRoles);
        Log.Information("  Courses:          {V}", Courses);
        Log.Information("  Sections:         {V}", Sections);
        Log.Information("  Lectures:         {V}", Lectures);
        Log.Information("  Question Banks:   {V}", QuestionBanks);
        Log.Information("  Questions:        {V}", Questions);
        Log.Information("  Options:          {V}", Options);
        Log.Information("  Exams:            {V}", Exams);
        Log.Information("  Exam-Questions:   {V}", ExamQuestions);
        Log.Information("  Plans:            {V}", Packages);
        Log.Information("  Enrollments:      {V}", Enrollments);
        Log.Information("  Coupons:          {V}", Coupons);
        Log.Information("  Blog Posts:       {V}", BlogPosts);
        Log.Information("  Tickets:          {V}", Tickets);
        Log.Information("  Ticket Replies:   {V}", TicketReplies);
        Log.Information("  Course Progress:  {V}", Progress);
        Log.Information("  Exam Attempts:    {V}", ExamAttempts);
        Log.Information("  Attempt Answers:  {V}", AttemptAnswers);
        Log.Information("  Ambassadors:      {V}", Ambassadors);
        Log.Information("  Settings:         {V}", Settings);
    }
}
