-- Parameterized reporting procedures used by the portal.
GO

-- Schedule health per project: milestones done, overdue, and next due date.
CREATE OR ALTER PROCEDURE dbo.usp_ProjectScheduleReport
    @DepartmentId INT  = NULL,
    @AsOf         DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @AsOf = COALESCE(@AsOf, CAST(SYSDATETIME() AS DATE));

    SELECT  p.ProjectId,
            p.Code,
            p.Name,
            d.Name                                                   AS Department,
            p.PlannedFinish,
            COUNT(m.MilestoneId)                                     AS TotalMilestones,
            SUM(CASE WHEN m.CompletedDate IS NOT NULL THEN 1 ELSE 0 END) AS CompletedMilestones,
            SUM(CASE WHEN m.CompletedDate IS NULL AND m.DueDate < @AsOf THEN 1 ELSE 0 END) AS OverdueMilestones,
            MIN(CASE WHEN m.CompletedDate IS NULL THEN m.DueDate END) AS NextDueDate
    FROM    dbo.Projects p
            JOIN dbo.Departments d ON d.DepartmentId = p.DepartmentId
            LEFT JOIN dbo.Milestones m ON m.ProjectId = p.ProjectId
    WHERE   p.Status IN ('Planned', 'Active', 'OnHold')
      AND   (@DepartmentId IS NULL OR p.DepartmentId = @DepartmentId)
    GROUP BY p.ProjectId, p.Code, p.Name, d.Name, p.PlannedFinish
    ORDER BY OverdueMilestones DESC, NextDueDate
    OPTION (RECOMPILE);   -- avoid a bad cached plan for the optional filter
END;
GO

-- Vendor on-time delivery rate over a date range.
CREATE OR ALTER PROCEDURE dbo.usp_VendorPerformance
    @From DATE,
    @To   DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT  v.VendorId,
            v.Name,
            v.Trade,
            COUNT(*)                                                         AS CompletedMilestones,
            SUM(CASE WHEN m.CompletedDate <= m.DueDate THEN 1 ELSE 0 END)    AS OnTime,
            CAST(100.0 * SUM(CASE WHEN m.CompletedDate <= m.DueDate THEN 1 ELSE 0 END)
                 / COUNT(*) AS DECIMAL(5,1))                                 AS OnTimePct,
            AVG(CAST(DATEDIFF(DAY, m.DueDate, m.CompletedDate) AS DECIMAL(6,1))) AS AvgDaysLate
    FROM    dbo.Milestones m
            JOIN dbo.Vendors v ON v.VendorId = m.VendorId
    WHERE   m.CompletedDate BETWEEN @From AND @To
    GROUP BY v.VendorId, v.Name, v.Trade
    ORDER BY OnTimePct ASC;
END;
GO
