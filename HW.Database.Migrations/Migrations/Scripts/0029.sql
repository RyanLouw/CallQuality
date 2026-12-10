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
        (SELECT COUNT(*)
         FROM dbo.Assessments
         WHERE AssessedBy = @Username
           AND AssessedOn >= @LocalStart AND AssessedOn < @LocalEnd
           AND DeletedAtUtc IS NULL) AS Assessments,
        CASE WHEN @IncludeReassessments = 1 THEN
            (SELECT COUNT(*)
             FROM dbo.Assessments
             WHERE ReassessedBy = @Username
               AND ReassessedOn >= @LocalStart AND ReassessedOn < @LocalEnd
               AND IsReassessed = 1 AND DeletedAtUtc IS NULL)
        ELSE 0 END AS Reassessments,
        (SELECT COUNT(DISTINCT TrainingId)
         FROM dbo.AssessmentTrainingLink
         WHERE TrainedByUserId = @UserId
           AND TrainedAtUtc >= @UtcStart AND TrainedAtUtc < @UtcEnd
           AND TrainingId IS NOT NULL) AS Trainings;
END;
