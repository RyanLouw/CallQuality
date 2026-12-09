
using CallQuality.Core.DataAccess.Context.Entities;
using CallQuality.Core.Manager.QuestionsManager.Models;

namespace CallQuality.Core.Manager.AssessmentsManager.Models;

public class ReassessmentDTO
{
    public ReassessmentDTO()
    {
    }

    public ReassessmentDTO(Assessment assessment, string? userEmail)
    {
        AssessmentID = assessment.AssessmentId;
        UserEmail = userEmail;
        ContactID = assessment.ContactId;
        FamilyIdentifier = assessment.FamilyIdentifier;
        PharmacyName = assessment.PharmacyName;
        OrderPharmacyName = assessment.OrderPharmacyName;
        CellNumber = assessment.CallDetails.FirstOrDefault()?.NumberAssessedOn;
        OrderID = assessment.OrderId;
        Pharmacy = assessment.PharmacyGroup;
        ProfileNumber = assessment.ProfileNumber;

        Questions = assessment.AssessmentDetails
            .OrderBy(d => d.QuestionId)
            .Select(d => new QuestionAnswerDTO(d, assessment.IsReassessed == true))
            .ToList();

        Recordings = assessment.CallDetails
            .Select(c => new RecordingDTO(c, assessment.Extension))
            .ToList();
    }

    public int AssessmentID { get; set; }

    public string? UserEmail { get; set; }

    public long? ContactID { get; set; }

    public string? FamilyIdentifier { get; set; }

    public string? PharmacyName { get; set; }

    public string? OrderPharmacyName { get; set; }

    public string? CellNumber { get; set; }

    public long? OrderID { get; set; }

    public string? Pharmacy { get; set; }

    public string? ProfileNumber { get; set; }

    public List<QuestionAnswerDTO> Questions { get; set; } = new();

    public List<RecordingDTO> Recordings { get; set; } = new();
}

