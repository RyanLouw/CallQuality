IF COL_LENGTH(N'dbo.Assessors', N'DeletedAtUtc') IS NULL
BEGIN
    ALTER TABLE dbo.Assessors ADD DeletedAtUtc datetime2 NULL;
END;

IF COL_LENGTH(N'dbo.Assessors', N'DeletedByUserId') IS NULL
BEGIN
    ALTER TABLE dbo.Assessors ADD DeletedByUserId uniqueidentifier NULL;
END;
