# V1 → V2 Migration Guide

This guide covers migrating data from FAME v1 (ASP.NET MVC + SQL Server) to FAME v2 (Modular Monolith + PostgreSQL).

## Prerequisites

- V1 database accessible (SQL Server)
- V2 database created and migrated (PostgreSQL)
- `dotnet` CLI available

## Migration Tool

```bash
cd tools/FAME.Migrator
dotnet run -- --v1 "Server=...;Database=FAME_DB;..." --v2 "Host=...;Database=fame_v2;..."
```

### Options

| Flag | Description |
|------|-------------|
| `--v1 <conn>` | V1 SQL Server connection string |
| `--v2 <conn>` | V2 PostgreSQL connection string |
| `--dry-run` | Preview only, no writes to V2 |

## Data Mapping

### Users

| V1 (AspNetUsers) | V2 (AspNetUsers) | Notes |
|-------------------|-------------------|-------|
| `Id` (NVARCHAR) | `V1UserId` | Preserved for lookup |
| `UserName` | `UserName` | |
| `Email` | `Email` | Normalized version auto-generated |
| `PasswordHash` | `V1PasswordHash` | V1 hash stored separately; user must reset password |
| `IsActive` | `IsActive` | |
| tbl_User.FirstName | `FirstName` | |
| tbl_User.LastName | `LastName` | |

**Important:** V1 uses ASP.NET Identity v2 password hashing. V2 uses Identity v8. Users migrated from V1 will need to reset their passwords. The V1 hash is preserved in `V1PasswordHash` for potential custom validation.

### Courses

| V1 (tbl_Courses) | V2 (Courses) | Notes |
|-------------------|--------------|-------|
| `Course_Id` | — | New GUID PK generated |
| `Course_Name` | `Title` | |
| `Course_Description` | `Description` | |
| `Course_Price` | `PriceAmount` + `PriceCurrency=PKR` | |
| `Course_Pic` | `ThumbnailUrl` | |
| `TeacherFid` | `InstructorId` | Mapped via V1UserId |
| `IsActive=1` → Published | `Status` | |

### Sections → Sections

| V1 (tbl_Section) | V2 (Sections) | Notes |
|-------------------|---------------|-------|
| `Section_ID` | — | New GUID PK |
| `Section_Name` | `Title` | |
| `Course_Fid` | `CourseId` | Mapped via V1→V2 course lookup |
| `SortID` | `SortOrder` | |

### Videos → Lectures

| V1 (tbl_Video) | V2 (Lectures) | Notes |
|-----------------|---------------|-------|
| `Video_Id` | — | New GUID PK |
| `Video_Name` | `Title` | |
| `Video_Path` | `ContentUrl` | |
| `Type` (0=Video,1=Text,2=Quiz,3=PDF) | `Type` (Video/Text/Quiz/Pdf) | |
| `Video_Length` | `DurationSeconds` | |

### Questions + Options

| V1 (tbl_Question) | V2 (Questions) | Notes |
|--------------------|----------------|-------|
| `Question` | `Stem` | |
| `AnsExplain` | `Explanation` | |
| `DifficultyLevel` (1-3) | `Difficulty` (Easy/Medium/Hard) | |
| `Tags` | — | Parsed into tags |

| V1 (tbl_Options) | V2 (QuestionOptions) | Notes |
|-------------------|-----------------------|-------|
| `OptionText` | `Text` | |
| `IsCorrect` | `IsCorrect` | |

### Packages → Subscription Plans

| V1 (tbl_Package) | V2 (SubscriptionPlans) | Notes |
|-------------------|-----------------------|-------|
| `PackageName` | `Name` | |
| `PackagePrice` | `PriceAmount` | Currency = PKR |
| `Duration` (days) | `DurationDays` | |

### Enrollments

| V1 (tbl_EnrollmentMaster) | V2 (StudentEnrollments) | Notes |
|---------------------------|------------------------|-------|
| `StudentFid` | `StudentId` | Mapped via V1UserId |
| `PackageId` | `SubscriptionPlanId` | |
| `Enrollment_Date` | `CreatedAt` | |
| `Enrollment_EndDate` | `ExpiresAt` | |
| `IsExpired=1` | `Status=Expired` | |

## Migration Order

1. Users (must be first — all other tables reference users)
2. Courses
3. Sections (FK → Courses)
4. Lectures (FK → Sections)
5. Questions + Options
6. Packages → Subscription Plans
7. Enrollments (FK → Users, Plans)
8. Coupons
9. Blog Posts
10. Support Tickets

## Post-Migration Steps

1. **Verify counts** — Compare row counts between V1 and V2
2. **Password reset** — Send password reset emails to all migrated users
3. **Image migration** — Copy `/Images/` folder from V1 to V2 storage
4. **DNS cutover** — Point domain to V2
5. **Monitor** — Watch Seq logs for errors after cutover
