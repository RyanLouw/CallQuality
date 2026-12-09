using CallQuality.Core.Manager.OperatorAssignmentManager.Models;


namespace CallQuality.Core.Manager.OperatorAssignmentManager;

public interface IOperatorManager
{
    Task<AssignmentVM> GetAssignmentAsync(string? managerId);
    Task<int> SaveAssignOperatorsAsync(int assessorId, List<string> operatorIds);
    Task DeleteAssignmentAsync(int rowKey);
    Task<int?> BulkUpdateSecondaryAssignmentsAsync(int assessorId, int? secondaryAssessorId, int[] assignmentRowKeys, DateOnly? start, DateOnly? end);
    Task UpdateSecondaryAssignmentAsync(int rowKey, int? secondaryAssessorId, DateTime? start, DateTime? end);
    Task UpdateAssignmentAsync(int rowKey, int assessorId, int? secondaryAssessorId, DateTime? start, DateTime? end);
    string GetRubixUrl(string? pharmacyGroup, string? familyIdentifier);
}
