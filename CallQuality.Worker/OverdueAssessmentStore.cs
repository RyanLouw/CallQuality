using System.Data;
using Microsoft.Data.SqlClient;

namespace CallQuality.Worker;

public sealed class OverdueAssessmentStore(string connectionString)
{
    private const string PendingTraining = """
        EXISTS (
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
            SELECT assessment.AssessmentID, assessment.AssessedOn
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
            candidates.Add(new OverdueAssessment(reader.GetInt32(0), reader.GetDateTime(1)));
        }

        return candidates;
    }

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

public sealed record OverdueAssessment(int AssessmentId, DateTime AssessedOn);
