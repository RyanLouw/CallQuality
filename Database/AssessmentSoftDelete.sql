IF COL_LENGTH(N'dbo.Assessments', N'DeletedAtUtc') IS NULL
    ALTER TABLE dbo.Assessments ADD DeletedAtUtc datetime2 NULL;
IF COL_LENGTH(N'dbo.Assessments', N'DeletedByUserId') IS NULL
    ALTER TABLE dbo.Assessments ADD DeletedByUserId uniqueidentifier NULL;
IF COL_LENGTH(N'dbo.Assessments', N'UpdatedAtUtc') IS NULL
    ALTER TABLE dbo.Assessments ADD UpdatedAtUtc datetime2 NULL;
IF COL_LENGTH(N'dbo.Assessments', N'UpdatedBy') IS NULL
    ALTER TABLE dbo.Assessments ADD UpdatedBy nvarchar(250) NULL;

IF OBJECT_ID(N'dbo.AssessmentChangeLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AssessmentChangeLog
    (
        LogId bigint IDENTITY(1, 1) NOT NULL PRIMARY KEY,
        AssessmentId int NOT NULL,
        ActionType nvarchar(40) NOT NULL,
        ChangedBy nvarchar(250) NOT NULL,
        ChangedOnUtc datetime2 NOT NULL,
        OldIsReassessed bit NULL,
        NewIsReassessed bit NULL,
        OldReassessmentScore int NULL,
        NewReassessmentScore int NULL,
        OldReassessedBy nvarchar(250) NULL,
        NewReassessedBy nvarchar(250) NULL,
        OldReassessedOn datetime2 NULL,
        NewReassessedOn datetime2 NULL,
        OldDeletedAtUtc datetime2 NULL,
        NewDeletedAtUtc datetime2 NULL,
        OldDeletedByUserId uniqueidentifier NULL,
        NewDeletedByUserId uniqueidentifier NULL,
        DetailChangesJson nvarchar(max) NULL
    );

    CREATE INDEX IX_AssessmentChangeLog_AssessmentId_ChangedOnUtc
        ON dbo.AssessmentChangeLog (AssessmentId, ChangedOnUtc);
END;
GO

CREATE OR ALTER PROCEDURE dbo.SoftDeleteAssessment
    @AssessmentId int,
    @ChangedByUserId uniqueidentifier
AS
BEGIN
    SET NOCOUNT ON;

    IF @ChangedByUserId IS NULL
        THROW 50001, 'The user who deleted the assessment is required.', 1;

    DECLARE @ChangedOnUtc datetime2 = SYSUTCDATETIME();

    UPDATE assessment
    SET DeletedAtUtc = @ChangedOnUtc,
        DeletedByUserId = @ChangedByUserId,
        UpdatedAtUtc = @ChangedOnUtc,
        UpdatedBy = CONVERT(nvarchar(36), @ChangedByUserId)
    OUTPUT inserted.AssessmentID, N'ASSESSMENT_SOFT_DELETE', inserted.UpdatedBy, @ChangedOnUtc,
        deleted.IsReassessed, inserted.IsReassessed,
        deleted.Reassessment_Score, inserted.Reassessment_Score,
        deleted.ReassessedBy, inserted.ReassessedBy,
        deleted.ReassessedOn, inserted.ReassessedOn,
        deleted.DeletedAtUtc, inserted.DeletedAtUtc,
        deleted.DeletedByUserId, inserted.DeletedByUserId
    INTO dbo.AssessmentChangeLog
        (AssessmentId, ActionType, ChangedBy, ChangedOnUtc,
         OldIsReassessed, NewIsReassessed, OldReassessmentScore, NewReassessmentScore,
         OldReassessedBy, NewReassessedBy, OldReassessedOn, NewReassessedOn,
         OldDeletedAtUtc, NewDeletedAtUtc, OldDeletedByUserId, NewDeletedByUserId)
    FROM dbo.Assessments AS assessment
    WHERE assessment.AssessmentID = @AssessmentId
        AND assessment.DeletedAtUtc IS NULL;

    SELECT @@ROWCOUNT AS [Value];
END;
GO

CREATE OR ALTER PROCEDURE dbo.ClearAssessmentReassessment
    @AssessmentId int,
    @ChangedByUserId uniqueidentifier
AS
BEGIN
    SET NOCOUNT ON;

    IF @ChangedByUserId IS NULL
        THROW 50002, 'The user who cleared the reassessment is required.', 1;

    DECLARE @ChangedOnUtc datetime2 = SYSUTCDATETIME();

    UPDATE assessment
    SET IsReassessed = NULL,
        Reassessment_Score = NULL,
        ReassessedBy = NULL,
        ReassessedOn = NULL,
        UpdatedAtUtc = @ChangedOnUtc,
        UpdatedBy = CONVERT(nvarchar(36), @ChangedByUserId)
    OUTPUT inserted.AssessmentID, N'REASSESSMENT_CLEARED', inserted.UpdatedBy, @ChangedOnUtc,
        deleted.IsReassessed, inserted.IsReassessed,
        deleted.Reassessment_Score, inserted.Reassessment_Score,
        deleted.ReassessedBy, inserted.ReassessedBy,
        deleted.ReassessedOn, inserted.ReassessedOn,
        deleted.DeletedAtUtc, inserted.DeletedAtUtc,
        deleted.DeletedByUserId, inserted.DeletedByUserId
    INTO dbo.AssessmentChangeLog
        (AssessmentId, ActionType, ChangedBy, ChangedOnUtc,
         OldIsReassessed, NewIsReassessed, OldReassessmentScore, NewReassessmentScore,
         OldReassessedBy, NewReassessedBy, OldReassessedOn, NewReassessedOn,
         OldDeletedAtUtc, NewDeletedAtUtc, OldDeletedByUserId, NewDeletedByUserId)
    FROM dbo.Assessments AS assessment
    WHERE assessment.AssessmentID = @AssessmentId
        AND assessment.DeletedAtUtc IS NULL
        AND (assessment.IsReassessed IS NOT NULL OR assessment.Reassessment_Score IS NOT NULL
             OR assessment.ReassessedBy IS NOT NULL OR assessment.ReassessedOn IS NOT NULL);

    SELECT @@ROWCOUNT AS [Value];
END;
GO
