namespace CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;

public sealed record AssessmentAdminListRow(
    int AssessmentId,
    DateTime AssessedOn,
    string? AssessedBy,
    string? Extension,
    string? PharmacyName,
    DateTime? ReassessedOn,
    string? ReassessedBy);
