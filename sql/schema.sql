-- LeonMC.CareScheduler -- Training Sample Schema (SQL Server)
-- Synthetic schema for SQL-querying practice. Mirrors the EF Core model in src/Api/Models.
-- No real Leon Medical Centers data or PHI is represented here or in any seed script.

IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'CareSchedulerTraining')
BEGIN
    CREATE DATABASE CareSchedulerTraining;
END
GO

USE CareSchedulerTraining;
GO

CREATE TABLE dbo.Providers (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    FullName      NVARCHAR(200) NOT NULL,
    Specialty     NVARCHAR(100) NOT NULL,
    ClinicLocation NVARCHAR(150) NOT NULL
);
GO

CREATE TABLE dbo.Patients (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    FirstName           NVARCHAR(100) NOT NULL,
    LastName            NVARCHAR(100) NOT NULL,
    DateOfBirth         DATE NOT NULL,
    PreferredLanguage   NVARCHAR(50) NOT NULL DEFAULT 'English',
    PrimaryProviderName NVARCHAR(200) NOT NULL,
    IsActive            BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE dbo.Appointments (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    PatientId   INT NOT NULL FOREIGN KEY REFERENCES dbo.Patients(Id),
    ProviderId  INT NOT NULL FOREIGN KEY REFERENCES dbo.Providers(Id),
    StartTime   DATETIME2 NOT NULL,
    EndTime     DATETIME2 NOT NULL,
    VisitType   NVARCHAR(100) NOT NULL DEFAULT 'Follow-up',
    Status      TINYINT NOT NULL DEFAULT 0, -- 0=Scheduled,1=Confirmed,2=CheckedIn,3=Completed,4=Cancelled,5=NoShow
    Notes       NVARCHAR(MAX) NULL
);
GO

CREATE INDEX IX_Appointments_ProviderId_StartTime ON dbo.Appointments (ProviderId, StartTime);
CREATE INDEX IX_Appointments_PatientId_StartTime ON dbo.Appointments (PatientId, StartTime);
GO

-- Sample query used in Session 3 / Session 4 exercises: provider utilization for a date range
-- (this is the SQL-level equivalent of ReportingService.GetProviderUtilizationAsync)
-- SELECT
--     p.Id AS ProviderId,
--     p.FullName AS ProviderName,
--     SUM(CASE WHEN a.Status IN (0,1) THEN 1 ELSE 0 END) AS ScheduledCount,
--     SUM(CASE WHEN a.Status = 3 THEN 1 ELSE 0 END) AS CompletedCount,
--     SUM(CASE WHEN a.Status = 4 THEN 1 ELSE 0 END) AS CancelledCount,
--     SUM(CASE WHEN a.Status = 5 THEN 1 ELSE 0 END) AS NoShowCount
-- FROM dbo.Appointments a
-- JOIN dbo.Providers p ON p.Id = a.ProviderId
-- WHERE a.StartTime BETWEEN @RangeStart AND @RangeEnd
-- GROUP BY p.Id, p.FullName;
