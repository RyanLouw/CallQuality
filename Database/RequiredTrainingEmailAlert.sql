IF OBJECT_ID(N'dbo.RequiredTrainingEmailAlert', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RequiredTrainingEmailAlert
    (
        AssessmentId int NOT NULL,
        ClaimId uniqueidentifier NOT NULL,
        ClaimedUntilUtc datetime2 NOT NULL,
        SentAtUtc datetime2 NULL,
        CONSTRAINT PK_RequiredTrainingEmailAlert PRIMARY KEY (AssessmentId)
    );
END;
