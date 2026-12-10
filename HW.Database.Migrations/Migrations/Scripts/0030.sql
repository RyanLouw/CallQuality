CREATE OR ALTER PROCEDURE dbo.GetHourlyKpiCounts
    @Username nvarchar(250),
    @UserId uniqueidentifier,
    @LocalStart datetime2,
    @LocalEnd datetime2,
    @UtcStart datetime2,
    @UtcEnd datetime2,
    @IncludeReassessments bit
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        hours.HourOfDay,
        (SELECT COUNT(*)
         FROM dbo.Assessments
         WHERE AssessedBy = @Username
           AND AssessedOn >= DATEADD(hour, hours.HourOfDay, @LocalStart)
           AND AssessedOn < DATEADD(hour, hours.HourOfDay + 1, @LocalStart)
           AND AssessedOn < @LocalEnd
           AND DeletedAtUtc IS NULL) AS Assessments,
        CASE WHEN @IncludeReassessments = 1 THEN
            (SELECT COUNT(*)
             FROM dbo.Assessments
             WHERE ReassessedBy = @Username
               AND ReassessedOn >= DATEADD(hour, hours.HourOfDay, @LocalStart)
               AND ReassessedOn < DATEADD(hour, hours.HourOfDay + 1, @LocalStart)
               AND ReassessedOn < @LocalEnd
               AND IsReassessed = 1 AND DeletedAtUtc IS NULL)
        ELSE 0 END AS Reassessments,
        (SELECT COUNT(DISTINCT TrainingId)
         FROM dbo.AssessmentTrainingLink
         WHERE TrainedByUserId = @UserId
           AND TrainedAtUtc >= DATEADD(hour, hours.HourOfDay, @UtcStart)
           AND TrainedAtUtc < DATEADD(hour, hours.HourOfDay + 1, @UtcStart)
           AND TrainedAtUtc < @UtcEnd
           AND TrainingId IS NOT NULL) AS Trainings
    FROM (VALUES (8), (9), (10), (11), (12), (13), (14), (15), (16)) AS hours(HourOfDay)
    ORDER BY hours.HourOfDay;
END;
