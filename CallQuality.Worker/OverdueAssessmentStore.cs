using System.Data;
using Microsoft.Data.SqlClient;

namespace CallQuality.Worker;

public sealed class OverdueAssessmentStore(string connectionString)
{
    private const string PendingTraining = """
        assessment.DeletedAtUtc IS NULL
        AND EXISTS (
            SELECT 1 FROM dbo.AssessmentDetails AS detail
            WHERE detail.AssessmentID = assessment.AssessmentID AND detail.AssessorAnswer = 0
        )
        AND NOT EXISTS (
            SELECT 1 FROM dbo.AssessmentTrainingLink AS training
            WHERE training.AssessmentId = assessment.AssessmentID AND training.TrainingId IS NOT NULL
        )
        """;

    public async Task<List<OverdueAssessment>> GetCandidatesAsync(
        DateTime from, DateTime cutoff, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
            SELECT assessment.AssessmentID, assessment.AssessedOn,
                assessment.Operator_ID, assessment.AssessedBy, assessment.Extension,
                assessment.PharmacyName, assessment.OrderPharmacyName, assessment.Assessment_Score
            FROM dbo.Assessments AS assessment
            WHERE assessment.AssessedOn >= @From AND assessment.AssessedOn <= @Cutoff
                AND {PendingTraining}
                AND NOT EXISTS (
                    SELECT 1 FROM dbo.RequiredTrainingEmailAlert AS alert
                    WHERE alert.AssessmentId = assessment.AssessmentID
                        AND (alert.SentAtUtc IS NOT NULL OR alert.ClaimedUntilUtc > SYSUTCDATETIME())
                )
            ORDER BY assessment.AssessedOn, assessment.AssessmentID;
            """;
        command.Parameters.Add("@From", SqlDbType.DateTime2).Value = from;
        command.Parameters.Add("@Cutoff", SqlDbType.DateTime2).Value = cutoff;

        var candidates = new List<OverdueAssessment>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            candidates.Add(new OverdueAssessment(
                reader.GetInt32(0), reader.GetDateTime(1), ReadText(reader, 2),
                ReadText(reader, 3), ReadText(reader, 4), ReadText(reader, 5),
                ReadText(reader, 6), reader.IsDBNull(7) ? null : reader.GetInt32(7)));
        }

        return candidates;
    }

    public async Task<Dictionary<Guid, string>> GetAgentNamesAsync(CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = "dbo.GetAllADUser";
        command.CommandType = CommandType.StoredProcedure;

        var names = new Dictionary<Guid, string>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var idColumn = reader.GetOrdinal("ID");
        var nameColumn = reader.GetOrdinal("DisplayName");
        while (await reader.ReadAsync(cancellationToken))
        {
            var name = ReadText(reader, nameColumn);
            if (Guid.TryParse(reader.GetValue(idColumn).ToString(), out var id) && !string.IsNullOrWhiteSpace(name))
            {
                names.TryAdd(id, name);
            }
        }

        return names;
    }

    private static string? ReadText(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);

    public async Task<bool> TryClaimAsync(int assessmentId, Guid claimId, CancellationToken cancellationToken)
    {
        var affected = await ExecuteAsync($"""
            MERGE dbo.RequiredTrainingEmailAlert WITH (HOLDLOCK) AS alert
            USING (
                SELECT assessment.AssessmentID
                FROM dbo.Assessments AS assessment
                WHERE assessment.AssessmentID = @AssessmentId AND {PendingTraining}
            ) AS candidate ON alert.AssessmentId = candidate.AssessmentID
            WHEN NOT MATCHED THEN
                INSERT (AssessmentId, ClaimId, ClaimedUntilUtc)
                VALUES (candidate.AssessmentID, @ClaimId, DATEADD(minute, 15, SYSUTCDATETIME()))
            WHEN MATCHED AND alert.SentAtUtc IS NULL AND alert.ClaimedUntilUtc <= SYSUTCDATETIME() THEN
                UPDATE SET ClaimId = @ClaimId, ClaimedUntilUtc = DATEADD(minute, 15, SYSUTCDATETIME());
            """, assessmentId, claimId, cancellationToken);

        return affected == 1;
    }

    public Task<int> MarkSentAsync(int assessmentId, Guid claimId, CancellationToken cancellationToken) =>
        ExecuteAsync("""
            UPDATE dbo.RequiredTrainingEmailAlert
            SET SentAtUtc = SYSUTCDATETIME()
            WHERE AssessmentId = @AssessmentId AND ClaimId = @ClaimId;
            """, assessmentId, claimId, cancellationToken);

    private async Task<int> ExecuteAsync(
        string sql, int assessmentId, Guid claimId, CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@AssessmentId", SqlDbType.Int).Value = assessmentId;
        command.Parameters.Add("@ClaimId", SqlDbType.UniqueIdentifier).Value = claimId;
        return await command.ExecuteNonQueryAsync(cancellationToken);
    }
}

public sealed record OverdueAssessment(
    int AssessmentId, DateTime AssessedOn, string? OperatorId, string? Assessor,
    string? Extension, string? Pharmacy, string? OrderPharmacy, int? Score);
