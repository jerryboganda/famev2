using FAME.Infrastructure.Persistence;
using FAME.Modules.Analytics.Domain;
using FAME.Modules.Assessment.Domain;
using FAME.Modules.Catalog.Domain;
using FAME.Modules.Certificate.Domain;
using FAME.Modules.Communication.Domain;
using FAME.Modules.Content.Domain;
using FAME.Modules.Enrollment.Domain;
using FAME.Modules.Payment.Domain;
using FAME.SharedKernel.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

using CatalogDifficulty = FAME.Modules.Catalog.Domain.DifficultyLevel;
using AssessmentDifficulty = FAME.Modules.Assessment.Domain.DifficultyLevel;

// ─────────────────────────────────────────────────────────────
//  FAME v2 — Development Data Seeder
//  Seeds realistic medical‐exam data for local development.
//  Usage: dotnet run --project tools/FAME.Seeder
// ─────────────────────────────────────────────────────────────

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .MinimumLevel.Information()
    .CreateLogger();

Log.Information("FAME v2 Seeder — starting");

const string connectionString =
    "Host=localhost;Port=5432;Database=fame_v2;Username=fame;Password=fame_dev_2026";

var services = new ServiceCollection();

// EF Core + Identity
services.AddDbContext<ApplicationDbContext>(opt =>
    opt.UseNpgsql(connectionString));

services.AddIdentityCore<ApplicationUser>(opt =>
    {
        opt.Password.RequireDigit = true;
        opt.Password.RequiredLength = 8;
        opt.Password.RequireUppercase = true;
        opt.Password.RequireNonAlphanumeric = true;
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Module assembly markers so DbContext discovers all configurations
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Catalog.CatalogModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Assessment.AssessmentModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Enrollment.EnrollmentModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Payment.PaymentModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Communication.CommunicationModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Certificate.CertificateModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Ambassador.AmbassadorModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Content.ContentModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Analytics.AnalyticsModule).Assembly));
services.AddSingleton(new ModuleAssemblyMarker(typeof(FAME.Modules.Identity.IdentityModule).Assembly));

services.AddLogging(cfg => cfg.AddSerilog());

using var sp = services.BuildServiceProvider();
using var scope = sp.CreateScope();

var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

// Migrate first
await db.Database.MigrateAsync();
Log.Information("Database migrated");

// Seed identity roles & super admin
await FAME.Modules.Identity.Services.IdentitySeeder.SeedAsync(sp);
Log.Information("Identity seeded");

// ── Guard: skip if already seeded ─────────────────────────────
if (await db.Set<ExamTrack>().AnyAsync())
{
    Log.Information("Development data already exists — skipping seed");
    return;
}

// ══════════════════════════════════════════════════════════════
//  1. EXAM TRACKS
// ══════════════════════════════════════════════════════════════

var tracks = new (string Name, string Slug, string Desc, int Sort)[]
{
    ("PLAB 1", "plab-1", "Professional & Linguistic Assessments Board Part 1 — UK pathway for international medical graduates", 1),
    ("PLAB 2", "plab-2", "Professional & Linguistic Assessments Board Part 2 — Clinical OSCE exam", 2),
    ("USMLE Step 1", "usmle-step-1", "United States Medical Licensing Examination — basic science foundations", 3),
    ("USMLE Step 2 CK", "usmle-step-2-ck", "Clinical knowledge examination for US licensure", 4),
    ("FCPS Part 1", "fcps-part-1", "Fellowship of College of Physicians & Surgeons Pakistan — Part 1", 5),
    ("FCPS Part 2", "fcps-part-2", "Fellowship of College of Physicians & Surgeons Pakistan — Part 2", 6),
    ("AMC CAT MCQ", "amc-cat-mcq", "Australian Medical Council Computer‐Adaptive Test", 7),
    ("MRCP Part 1", "mrcp-part-1", "Membership of the Royal Colleges — written Part 1", 8),
    ("NEET PG", "neet-pg", "National Eligibility Entrance Test for Post‐Graduate Medicine — India", 9),
    ("PMDC NEB", "pmdc-neb", "Pakistan Medical & Dental Council National Examination Board", 10),
};

var trackEntities = new List<ExamTrack>();
foreach (var (name, slug, desc, sort) in tracks)
{
    var t = ExamTrack.Create(name, slug, desc, sortOrder: sort);
    trackEntities.Add(t);
}

db.Set<ExamTrack>().AddRange(trackEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} exam tracks", trackEntities.Count);

// ══════════════════════════════════════════════════════════════
//  2. TAGS
// ══════════════════════════════════════════════════════════════

var tagDefs = new (string Name, string Slug, string? Color)[]
{
    ("Anatomy", "anatomy", "#3B82F6"),
    ("Physiology", "physiology", "#10B981"),
    ("Biochemistry", "biochemistry", "#F59E0B"),
    ("Pharmacology", "pharmacology", "#EF4444"),
    ("Pathology", "pathology", "#8B5CF6"),
    ("Microbiology", "microbiology", "#EC4899"),
    ("Surgery", "surgery", "#06B6D4"),
    ("Medicine", "medicine", "#14B8A6"),
    ("Paediatrics", "paediatrics", "#F97316"),
    ("Obstetrics & Gynaecology", "obs-gynae", "#A855F7"),
    ("Psychiatry", "psychiatry", "#6366F1"),
    ("Ophthalmology", "ophthalmology", "#84CC16"),
    ("ENT", "ent", "#D946EF"),
    ("Dermatology", "dermatology", "#FB923C"),
    ("Radiology", "radiology", "#22D3EE"),
    ("Most Popular", "most-popular", "#0F766E"),
    ("New", "new", "#059669"),
    ("Free", "free", "#2563EB"),
};

var tagEntities = new List<Tag>();
foreach (var (name, slug, color) in tagDefs)
{
    tagEntities.Add(Tag.Create(name, slug, color));
}

db.Set<Tag>().AddRange(tagEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} tags", tagEntities.Count);

// helper
Tag TagBySlug(string slug) => tagEntities.First(t => t.Slug == slug);

// ══════════════════════════════════════════════════════════════
//  3. COURSES  (2 per track = 20 courses)
// ══════════════════════════════════════════════════════════════

var courseEntities = new List<Course>();
var sectionEntities = new List<Section>();
var lectureEntities = new List<Lecture>();
var courseTagEntities = new List<CourseTag>();

string[] subjects = ["Anatomy", "Physiology", "Biochemistry", "Pharmacology", "Pathology",
    "Microbiology", "Surgery", "Medicine", "Paediatrics", "Obstetrics & Gynaecology"];

int courseIdx = 0;
foreach (var track in trackEntities)
{
    for (int c = 0; c < 2; c++)
    {
        var subj = subjects[(courseIdx + c) % subjects.Length];
        var title = $"{subj} for {track.Name}";
        var slug = $"{subj.ToLowerInvariant().Replace(" & ", "-").Replace(" ", "-")}-{track.Slug}";

        var course = Course.Create(
            title: title,
            slug: slug,
            examTrackId: track.Id,
            subtitle: $"Comprehensive {subj.ToLowerInvariant()} review for {track.Name} candidates",
            description: $"<p>Master {subj.ToLowerInvariant()} concepts tested in the {track.Name} exam. " +
                         $"This course covers high‐yield topics, clinical correlations, and past‐paper patterns.</p>",
            level: c == 0 ? CatalogDifficulty.Beginner : CatalogDifficulty.Intermediate,
            pricePkr: c == 0 ? 2999m : 4999m,
            priceUsd: c == 0 ? 9.99m : 19.99m,
            instructorName: c == 0 ? "Dr. Sarah Ahmed" : "Dr. Ali Khan");

        course.Publish();
        courseEntities.Add(course);

        // 3 sections per course = 60 total
        for (int s = 0; s < 3; s++)
        {
            var section = Section.Create(
                title: $"Week {s + 1} — {subj} Essentials Part {s + 1}",
                courseId: course.Id,
                description: $"Topics covered in week {s + 1} of the {subj.ToLowerInvariant()} module",
                sortOrder: s);

            sectionEntities.Add(section);

            // 4 lectures per section = 240 total
            for (int l = 0; l < 4; l++)
            {
                var lect = Lecture.Create(
                    title: $"Lecture {s * 4 + l + 1}: {subj} Topic {l + 1}",
                    sectionId: section.Id,
                    type: l == 3 ? LectureType.Text : LectureType.Video,
                    description: $"Detailed coverage of {subj.ToLowerInvariant()} concepts — part {l + 1}",
                    videoUrl: l < 3 ? $"https://cdn.example.com/videos/{track.Slug}/{slug}/lecture-{s * 4 + l + 1}.mp4" : null,
                    contentHtml: l == 3 ? $"<h2>{subj} Summary Notes</h2><p>Review notes for week {s + 1}.</p>" : null,
                    durationMinutes: l < 3 ? 15 + (l * 5) : 0,
                    isFreePreview: s == 0 && l == 0,
                    sortOrder: l);

                lectureEntities.Add(lect);
            }
        }

        // Tags
        var tagSlug = subj.ToLowerInvariant().Replace(" & ", "-").Replace(" ", "-");
        var matchTag = tagEntities.FirstOrDefault(t => t.Slug == tagSlug);
        if (matchTag is not null)
            courseTagEntities.Add(CourseTag.Create(course.Id, matchTag.Id));

        if (c == 0)
            courseTagEntities.Add(CourseTag.Create(course.Id, TagBySlug("most-popular").Id));
    }

    courseIdx += 2;
}

db.Set<Course>().AddRange(courseEntities);
db.Set<Section>().AddRange(sectionEntities);
db.Set<Lecture>().AddRange(lectureEntities);
db.Set<CourseTag>().AddRange(courseTagEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Courses} courses, {Sections} sections, {Lectures} lectures",
    courseEntities.Count, sectionEntities.Count, lectureEntities.Count);

// ══════════════════════════════════════════════════════════════
//  4. QUESTION BANKS + QUESTIONS  (1 bank per track, 20 questions each)
// ══════════════════════════════════════════════════════════════

var bankEntities = new List<QuestionBank>();
var questionEntities = new List<Question>();

string[] stems =
[
    "Which of the following is the most common cause of {0} in clinical practice?",
    "A 45-year-old patient presents with symptoms related to {0}. What is the most likely diagnosis?",
    "Which investigation is MOST specific for diagnosing {0}-related conditions?",
    "Regarding the pathophysiology of {0}, which statement is CORRECT?",
    "A 30-year-old female presents with acute {0} symptoms. The FIRST-LINE treatment is:",
    "Which embryological derivative is primarily associated with {0}?",
    "In the context of {0}, which receptor is primarily targeted by the therapeutic agent?",
    "Which clinical sign is PATHOGNOMONIC for {0}?",
    "A patient on medication for {0} develops a serious adverse effect. Which drug is most likely responsible?",
    "Regarding the epidemiology of {0}, which age group is most commonly affected?",
    "What is the gold standard investigation for {0}?",
    "Which of the following is a contraindication for the treatment of {0}?",
    "A 55-year-old male with a history of {0} presents with an acute complication. What is the IMMEDIATE management?",
    "Which genetic mutation is most commonly associated with {0}?",
    "In {0}, which laboratory finding would you expect to see?",
    "A child presents with features suggestive of {0}. The most appropriate initial investigation is:",
    "Which of the following drugs is used as prophylaxis for {0}?",
    "Regarding the surgical management of {0}, which approach is preferred?",
    "The prognosis of {0} is BEST predicted by which factor?",
    "Which imaging modality is most sensitive for early detection of {0}?",
];

string[] topicPrefixes = ["cardiovascular disease", "respiratory failure", "renal dysfunction",
    "hepatobiliary disorder", "endocrine disturbance", "neurological deficit",
    "musculoskeletal injury", "haematological malignancy", "infectious disease", "autoimmune condition"];

foreach (var track in trackEntities)
{
    var subjectForBank = subjects[trackEntities.IndexOf(track) % subjects.Length];
    var bank = QuestionBank.Create(
        name: $"{track.Name} — {subjectForBank}",
        slug: $"{track.Slug}-{subjectForBank.ToLowerInvariant().Replace(" & ", "-").Replace(" ", "-")}",
        description: $"Question bank covering {subjectForBank.ToLowerInvariant()} for {track.Name} candidates",
        examTrackId: track.Id);
    bankEntities.Add(bank);

    for (int q = 0; q < 20; q++)
    {
        var topic = topicPrefixes[q % topicPrefixes.Length];
        var question = Question.Create(
            stem: string.Format(stems[q], topic),
            questionBankId: bank.Id,
            explanation: $"<p>The correct answer relates to a well-established clinical principle in {subjectForBank.ToLowerInvariant()}. " +
                         $"This concept is frequently tested in {track.Name} examinations.</p>",
            difficulty: q < 7 ? AssessmentDifficulty.Easy : q < 14 ? AssessmentDifficulty.Medium : AssessmentDifficulty.Hard,
            subject: subjectForBank,
            topic: topic,
            year: q < 10 ? 2024 : 2025,
            sortOrder: q);

        question.Approve();

        // 4 options, one correct
        int correctIdx = q % 4;
        string[] optLabels = ["A", "B", "C", "D"];
        for (int o = 0; o < 4; o++)
        {
            question.AddOption(
                label: optLabels[o],
                text: o == correctIdx
                    ? $"Correct option — the key finding associated with {topic}"
                    : $"Distractor {optLabels[o]} — a plausible but incorrect option for {topic}",
                isCorrect: o == correctIdx,
                explanation: o == correctIdx
                    ? $"This is correct because it directly addresses the mechanism in {topic}."
                    : $"This is incorrect. While related, this option describes a different aspect of {topic}.");
        }

        questionEntities.Add(question);
    }
}

db.Set<QuestionBank>().AddRange(bankEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Banks} question banks, {Questions} questions ({Options} options)",
    bankEntities.Count, questionEntities.Count, questionEntities.Count * 4);

// ══════════════════════════════════════════════════════════════
//  5. EXAMS  (2 per track = 20 exams)
// ══════════════════════════════════════════════════════════════

var examEntities = new List<Exam>();
var examQuestionEntities = new List<ExamQuestion>();

for (int t = 0; t < trackEntities.Count; t++)
{
    var track = trackEntities[t];
    var bank = bankEntities[t];
    var bankQuestions = questionEntities
        .Where(q => q.QuestionBankId == bank.Id)
        .ToList();

    // Practice exam (10 questions, untimed)
    var practiceExam = Exam.Create(
        title: $"{track.Name} Practice Test",
        slug: $"{track.Slug}-practice-test",
        totalQuestions: 10,
        type: ExamType.Practice,
        description: $"A quick 10-question practice test covering {track.Name} topics",
        timeLimitMinutes: null,
        passingPercentage: 60,
        examTrackId: track.Id,
        questionBankId: bank.Id);
    practiceExam.Publish();
    examEntities.Add(practiceExam);

    for (int i = 0; i < 10 && i < bankQuestions.Count; i++)
    {
        examQuestionEntities.Add(ExamQuestion.Create(practiceExam.Id, bankQuestions[i].Id, i));
    }

    // Mock exam (20 questions, timed)
    var mockExam = Exam.Create(
        title: $"{track.Name} Full Mock Exam",
        slug: $"{track.Slug}-full-mock",
        totalQuestions: 20,
        type: ExamType.Mock,
        description: $"Full-length mock examination simulating the {track.Name} test conditions",
        timeLimitMinutes: 60,
        passingPercentage: 70,
        maxAttempts: 3,
        examTrackId: track.Id,
        questionBankId: bank.Id);
    mockExam.Publish();
    examEntities.Add(mockExam);

    for (int i = 0; i < bankQuestions.Count; i++)
    {
        examQuestionEntities.Add(ExamQuestion.Create(mockExam.Id, bankQuestions[i].Id, i));
    }
}

db.Set<Exam>().AddRange(examEntities);
db.Set<ExamQuestion>().AddRange(examQuestionEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Exams} exams, {Links} exam-question links", examEntities.Count, examQuestionEntities.Count);

// ══════════════════════════════════════════════════════════════
//  6. STUDENT USERS  (5 demo students)
// ══════════════════════════════════════════════════════════════

var students = new (string First, string Last, string Email, string City, string Country)[]
{
    ("Fatima", "Noor", "fatima@demo.fame.pk", "Karachi", "Pakistan"),
    ("Ahmed", "Raza", "ahmed@demo.fame.pk", "Lahore", "Pakistan"),
    ("Priya", "Sharma", "priya@demo.fame.pk", "Mumbai", "India"),
    ("James", "Okonkwo", "james@demo.fame.pk", "Lagos", "Nigeria"),
    ("Sarah", "Mitchell", "sarah@demo.fame.pk", "London", "United Kingdom"),
};

var studentUsers = new List<ApplicationUser>();
foreach (var (first, last, email, city, country) in students)
{
    var existing = await userManager.FindByEmailAsync(email);
    if (existing is not null)
    {
        studentUsers.Add(existing);
        continue;
    }

    var user = new ApplicationUser
    {
        Id = Guid.CreateVersion7(),
        UserName = email,
        Email = email,
        FirstName = first,
        LastName = last,
        City = city,
        Country = country,
        EmailConfirmed = true,
        IsActive = true,
        IsOnboarded = true,
        CreatedAt = DateTimeOffset.UtcNow.AddDays(-30)
    };

    var result = await userManager.CreateAsync(user, "Student@2026!");
    if (result.Succeeded)
    {
        await userManager.AddToRoleAsync(user, FameRoles.Student);
        studentUsers.Add(user);
    }
}

Log.Information("Seeded {Count} student users", studentUsers.Count);

// ══════════════════════════════════════════════════════════════
//  7. INSTRUCTOR USER
// ══════════════════════════════════════════════════════════════

var instructorEmail = "instructor@demo.fame.pk";
var instructorUser = await userManager.FindByEmailAsync(instructorEmail);
if (instructorUser is null)
{
    instructorUser = new ApplicationUser
    {
        Id = Guid.CreateVersion7(),
        UserName = instructorEmail,
        Email = instructorEmail,
        FirstName = "Dr. Sarah",
        LastName = "Ahmed",
        City = "Islamabad",
        Country = "Pakistan",
        EmailConfirmed = true,
        IsActive = true,
        IsOnboarded = true,
        CreatedAt = DateTimeOffset.UtcNow.AddDays(-90)
    };

    var result = await userManager.CreateAsync(instructorUser, "Instructor@2026!");
    if (result.Succeeded)
        await userManager.AddToRoleAsync(instructorUser, FameRoles.Instructor);
}

Log.Information("Instructor user seeded");

// ══════════════════════════════════════════════════════════════
//  8. SUBSCRIPTION PLANS
// ══════════════════════════════════════════════════════════════

var planEntities = new List<SubscriptionPlan>();

// Per-track monthly plans for top 4 tracks
for (int t = 0; t < 4 && t < trackEntities.Count; t++)
{
    var track = trackEntities[t];
    planEntities.Add(SubscriptionPlan.Create(
        name: $"{track.Name} Monthly",
        slug: $"{track.Slug}-monthly",
        pricePkr: 1999m,
        durationDays: 30,
        interval: BillingInterval.Monthly,
        description: $"Monthly access to all {track.Name} courses, mock exams, and question banks",
        priceUsd: 7.99m,
        examTrackId: track.Id,
        featuresJson: """["Unlimited mock exams","Question bank access","Progress tracking","Certificate on completion"]"""));
}

// All-Access plans
planEntities.Add(SubscriptionPlan.Create(
    name: "All Access — Monthly",
    slug: "all-access-monthly",
    pricePkr: 3999m,
    durationDays: 30,
    interval: BillingInterval.Monthly,
    description: "Full platform access — every exam track, every course, every question bank",
    priceUsd: 14.99m,
    isAllAccess: true,
    featuresJson: """["All exam tracks","All courses","All mock exams","Priority support","Certificates"]"""));

planEntities.Add(SubscriptionPlan.Create(
    name: "All Access — Yearly",
    slug: "all-access-yearly",
    pricePkr: 29999m,
    durationDays: 365,
    interval: BillingInterval.Yearly,
    description: "Best value — full platform access for an entire year",
    priceUsd: 99.99m,
    isAllAccess: true,
    featuresJson: """["All exam tracks","All courses","All mock exams","Priority support","Certificates","2 months free"]"""));

planEntities.Add(SubscriptionPlan.Create(
    name: "Lifetime Access",
    slug: "lifetime-access",
    pricePkr: 49999m,
    durationDays: 0, // lifetime
    interval: BillingInterval.OneTime,
    description: "One-time payment for permanent access to the entire platform",
    priceUsd: 199.99m,
    isAllAccess: true,
    featuresJson: """["Lifetime access","All exam tracks","All courses","All mock exams","Priority support","Certificates"]"""));

db.Set<SubscriptionPlan>().AddRange(planEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} subscription plans", planEntities.Count);

// ══════════════════════════════════════════════════════════════
//  9. ENROLLMENTS  (each student → All Access Monthly)
// ══════════════════════════════════════════════════════════════

var allAccessMonthly = planEntities.First(p => p.Slug == "all-access-monthly");

var enrollmentEntities = new List<StudentEnrollment>();
foreach (var student in studentUsers)
{
    enrollmentEntities.Add(StudentEnrollment.Create(
        studentId: student.Id,
        planId: allAccessMonthly.Id,
        durationDays: 30,
        amountPaid: 3999m,
        currency: "PKR"));
}

db.Set<StudentEnrollment>().AddRange(enrollmentEntities);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} enrollments", enrollmentEntities.Count);

// ══════════════════════════════════════════════════════════════
//  10. COUPONS
// ══════════════════════════════════════════════════════════════

var coupons = new[]
{
    Coupon.Create("WELCOME20", CouponType.Percentage, 20m, 1000,
        description: "20% off for new students",
        validUntil: DateTimeOffset.UtcNow.AddMonths(6)),

    Coupon.Create("FAME500", CouponType.FixedAmount, 500m, 500,
        description: "PKR 500 off any plan",
        validUntil: DateTimeOffset.UtcNow.AddMonths(3)),

    Coupon.Create("EARLYBIRD", CouponType.Percentage, 30m, 200,
        description: "30% early bird discount",
        validUntil: DateTimeOffset.UtcNow.AddMonths(1)),
};

db.Set<Coupon>().AddRange(coupons);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} coupons", coupons.Length);

// ══════════════════════════════════════════════════════════════
//  11. CMS PAGES, BLOG POSTS, FAQs
// ══════════════════════════════════════════════════════════════

var pages = new[]
{
    CmsPage.Create("About Us", "about",
        "<h1>About First Aid Made Easy</h1><p>FAME is Pakistan's leading medical exam preparation platform. " +
        "Founded by medical professionals, we provide comprehensive study materials, mock exams, and " +
        "question banks for PLAB, USMLE, FCPS, and other international medical examinations.</p>"),

    CmsPage.Create("Terms of Service", "terms",
        "<h1>Terms of Service</h1><p>By using FAME, you agree to these terms. " +
        "All content is for educational purposes only.</p>"),

    CmsPage.Create("Privacy Policy", "privacy",
        "<h1>Privacy Policy</h1><p>We take your privacy seriously. " +
        "Your personal data is securely stored and never shared with third parties.</p>"),

    CmsPage.Create("Contact Us", "contact",
        "<h1>Contact Us</h1><p>Email: support@firstaidmadeeasy.com.pk<br/>" +
        "Phone: +92-XXX-XXXXXXX<br/>WhatsApp: +92-XXX-XXXXXXX</p>"),
};

foreach (var p in pages) p.Publish();

var adminUser = await userManager.FindByEmailAsync("admin@firstaidmadeeasy.com.pk");
var authorId = adminUser?.Id ?? Guid.CreateVersion7();

var blogs = new[]
{
    BlogPost.Create(
        "How to Pass PLAB 1 on Your First Attempt",
        "how-to-pass-plab-1-first-attempt",
        "A comprehensive guide with tips, resources, and study strategies for PLAB 1 success.",
        "<h2>Introduction</h2><p>The PLAB 1 exam is the first step for international medical graduates seeking to practise in the UK. " +
        "With the right strategy, you can pass on your first attempt.</p>" +
        "<h2>Study Plan</h2><p>We recommend a 3-month structured study plan covering all major topics.</p>" +
        "<h2>Key Resources</h2><p>Use FAME's question banks alongside standard textbooks for the best results.</p>",
        authorId, "Admin",
        tags: "PLAB,Study Tips,Exam Strategy"),

    BlogPost.Create(
        "USMLE vs PLAB: Which Path is Right for You?",
        "usmle-vs-plab-comparison",
        "A detailed comparison of the two most popular pathways for international medical graduates.",
        "<h2>Overview</h2><p>Both the USMLE and PLAB open doors to practising medicine abroad, but they suit different career goals.</p>" +
        "<h2>Cost Comparison</h2><p>The USMLE pathway is significantly more expensive but offers higher earning potential.</p>",
        authorId, "Admin",
        tags: "USMLE,PLAB,Career Guidance"),

    BlogPost.Create(
        "Top 10 High-Yield Topics for FCPS Part 1",
        "top-10-high-yield-topics-fcps-part-1",
        "Focus your study time on these frequently tested FCPS Part 1 topics.",
        "<h2>Must-Know Topics</h2><p>Based on analysis of past papers, these 10 topics appear most frequently.</p>" +
        "<ol><li>Pharmacology — Drug Mechanisms</li><li>Anatomy — Upper Limb</li>" +
        "<li>Pathology — Neoplasia</li><li>Physiology — Renal</li><li>Biochemistry — Enzymes</li></ol>",
        authorId, "Admin",
        tags: "FCPS,High Yield,Study Tips"),
};

foreach (var b in blogs) b.Publish();

var faqs = new[]
{
    Faq.Create("How do I create an account?",
        "Click 'Sign Up' on the homepage, enter your details, and verify your email address.",
        "Account", 0),
    Faq.Create("What payment methods do you accept?",
        "We accept JazzCash, Easypaisa, bank transfer, and Stripe (for international cards).",
        "Billing", 1),
    Faq.Create("Can I get a refund?",
        "Refunds are available within 7 days of purchase if you haven't completed more than 20% of the course content.",
        "Billing", 2),
    Faq.Create("How do mock exams work?",
        "Mock exams simulate real exam conditions with timed sessions, randomised questions, and instant results with explanations.",
        "Exams", 3),
    Faq.Create("How do I download my certificate?",
        "After completing a course or passing an exam, go to your Dashboard → Certificates and click Download PDF.",
        "Certificates", 4),
    Faq.Create("Is the content updated for 2026?",
        "Yes! Our team of doctors regularly updates all question banks and course materials to reflect the latest exam patterns.",
        "Content", 5),
    Faq.Create("Can I access FAME on my phone?",
        "Absolutely. FAME is fully responsive and works on any device — phone, tablet, or desktop.",
        "General", 6),
    Faq.Create("How do I become a FAME Ambassador?",
        "Apply through the Ambassador Programme page. Earn commissions by referring students to FAME.",
        "Ambassador", 7),
};

db.Set<CmsPage>().AddRange(pages);
db.Set<BlogPost>().AddRange(blogs);
db.Set<Faq>().AddRange(faqs);
await db.SaveChangesAsync();
Log.Information("Seeded {Pages} CMS pages, {Blogs} blog posts, {Faqs} FAQs",
    pages.Length, blogs.Length, faqs.Length);

// ══════════════════════════════════════════════════════════════
//  12. CERTIFICATE TEMPLATE
// ══════════════════════════════════════════════════════════════

var certTemplate = CertificateTemplate.Create(
    name: "Standard Completion Certificate",
    templateHtml: """
        <div style="text-align:center;padding:40px;border:3px solid #0F766E;font-family:serif;">
            <h1 style="color:#0F766E;">Certificate of Completion</h1>
            <p style="font-size:18px;">This is to certify that</p>
            <h2>{{StudentName}}</h2>
            <p>has successfully completed</p>
            <h3>{{CourseName}}</h3>
            <p>with a score of <strong>{{Score}}%</strong></p>
            <p>Issued on {{Date}}</p>
            <p style="font-size:12px;color:#666;">Verification: {{VerificationCode}}</p>
        </div>
        """,
    description: "Default certificate template for course completion");

db.Set<CertificateTemplate>().Add(certTemplate);
await db.SaveChangesAsync();
Log.Information("Seeded certificate template");

// ══════════════════════════════════════════════════════════════
//  13. FEATURE FLAGS
// ══════════════════════════════════════════════════════════════

var flags = new[]
{
    FeatureFlag.Create("ambassador_programme", "Enable the Ambassador referral programme", isEnabled: true),
    FeatureFlag.Create("live_classes", "Enable live class scheduling and video", isEnabled: false),
    FeatureFlag.Create("ai_question_generator", "AI-powered question generation from lecture content", isEnabled: false),
    FeatureFlag.Create("stripe_payments", "Enable Stripe international payments", isEnabled: true),
    FeatureFlag.Create("jazzcash_payments", "Enable JazzCash local payments", isEnabled: true),
    FeatureFlag.Create("certificate_generation", "Enable automated certificate PDF generation", isEnabled: true),
    FeatureFlag.Create("email_marketing", "Enable Brevo email marketing integration", isEnabled: false),
    FeatureFlag.Create("dark_mode", "Enable dark mode toggle for students", isEnabled: false),
};

db.Set<FeatureFlag>().AddRange(flags);
await db.SaveChangesAsync();
Log.Information("Seeded {Count} feature flags", flags.Length);

// ══════════════════════════════════════════════════════════════
//  14. ANNOUNCEMENTS + NOTIFICATIONS
// ══════════════════════════════════════════════════════════════

var announcement = Announcement.Create(
    "Welcome to FAME v2!",
    "We're excited to launch the new platform. Enjoy updated courses, new question banks, and a fresh interface.",
    AnnouncementAudience.All);
announcement.Publish();

db.Set<Announcement>().Add(announcement);

foreach (var student in studentUsers)
{
    db.Set<Notification>().Add(Notification.Create(
        student.Id,
        "Welcome to FAME!",
        "Your account is set up and ready. Start exploring courses and mock exams.",
        NotificationType.Info,
        "/dashboard"));
}

await db.SaveChangesAsync();
Log.Information("Seeded announcements and notifications");

// ══════════════════════════════════════════════════════════════
//  DONE
// ══════════════════════════════════════════════════════════════

Log.Information("═══════════════════════════════════════════════");
Log.Information("  FAME v2 development data seeded successfully!");
Log.Information("  Exam Tracks:        {Count}", trackEntities.Count);
Log.Information("  Tags:               {Count}", tagEntities.Count);
Log.Information("  Courses:            {Count}", courseEntities.Count);
Log.Information("  Questions:          {Count}", questionEntities.Count);
Log.Information("  Exams:              {Count}", examEntities.Count);
Log.Information("  Students:           {Count}", studentUsers.Count);
Log.Information("  Plans:              {Count}", planEntities.Count);
Log.Information("  Enrollments:        {Count}", enrollmentEntities.Count);
Log.Information("═══════════════════════════════════════════════");
Log.Information("  Demo student login:  fatima@demo.fame.pk / Student@2026!");
Log.Information("  Instructor login:    instructor@demo.fame.pk / Instructor@2026!");
Log.Information("  Admin login:         admin@firstaidmadeeasy.com.pk / Admin@Fame2026!");
Log.Information("═══════════════════════════════════════════════");
