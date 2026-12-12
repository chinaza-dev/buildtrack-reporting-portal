-- BuildTrack schema (SQL Server 2019+)
SET NOCOUNT ON;
GO

CREATE TABLE dbo.Departments (
    DepartmentId   INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE dbo.Vendors (
    VendorId       INT IDENTITY(1,1) PRIMARY KEY,
    Name           NVARCHAR(150) NOT NULL,
    Trade          NVARCHAR(60)  NOT NULL,          -- e.g. Framing, Electrical, Plumbing
    IsActive       BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Projects (
    ProjectId      INT IDENTITY(1,1) PRIMARY KEY,
    Code           VARCHAR(20)   NOT NULL UNIQUE,   -- e.g. OTT-RIV-014
    Name           NVARCHAR(150) NOT NULL,
    DepartmentId   INT NOT NULL REFERENCES dbo.Departments(DepartmentId),
    PlannedStart   DATE NOT NULL,
    PlannedFinish  DATE NOT NULL,
    Status         VARCHAR(20) NOT NULL DEFAULT 'Planned'
        CHECK (Status IN ('Planned','Active','OnHold','Complete')),
    CONSTRAINT CK_Projects_Dates CHECK (PlannedFinish >= PlannedStart)
);

CREATE TABLE dbo.Milestones (
    MilestoneId    INT IDENTITY(1,1) PRIMARY KEY,
    ProjectId      INT NOT NULL REFERENCES dbo.Projects(ProjectId),
    VendorId       INT NULL REFERENCES dbo.Vendors(VendorId),
    Name           NVARCHAR(150) NOT NULL,
    DueDate        DATE NOT NULL,
    CompletedDate  DATE NULL
);

CREATE INDEX IX_Milestones_Project_Due ON dbo.Milestones (ProjectId, DueDate) INCLUDE (CompletedDate, VendorId);
CREATE INDEX IX_Milestones_Vendor ON dbo.Milestones (VendorId) INCLUDE (DueDate, CompletedDate);
GO
