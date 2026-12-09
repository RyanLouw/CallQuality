using CallQuality.Core.DataAccess.ADUsersDataAccess;
using CallQuality.Core.DataAccess.ADUsersDataAccess.Models;
using CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;
using CallQuality.Core.DataAccess.Context.Entities;
using CallQuality.Core.Helpers;
using CallQuality.Core.Manager.Models.CallQualityDTOs;
using CallQuality.Core.Manager.OperatorAssignmentManager.Models;
using CallQuality.DataAccess.CallQualityDataAccess.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CallQuality.Core.Manager.OperatorAssignmentManager;

public class OperatorManager : IOperatorManager
{
    private readonly ILogger<OperatorManager> _logger;
    private readonly ICallQualityDataAccess _CallQualityDataAccess;
    private readonly IADUsersDataAccess _ADUsersDataAccess;
    private readonly IUserSession _userSession;
    private readonly IConfiguration _configuration;


    public OperatorManager(
        ILogger<OperatorManager> logger,
        ICallQualityDataAccess callQualityDataAccess,
        IADUsersDataAccess adUsersDataAccess,
        IUserSession userSession,
        IConfiguration configuration)
    {
        _logger = logger;
        _CallQualityDataAccess = callQualityDataAccess;
        _ADUsersDataAccess = adUsersDataAccess;
        _userSession = userSession;
        _configuration = configuration; 
    }

    public async Task<AssignmentVM> GetAssignmentAsync(string? managerId)
    {
        var vm = new AssignmentVM();

        var allUsers = await _CallQualityDataAccess.GetAllUsersAsync();
        var managers = await _ADUsersDataAccess.GetManagersAsync();
        var assessors = await _CallQualityDataAccess.GetAllAssessorsAsync();
        var operatorAssignments = await _CallQualityDataAccess.GetOperatorAssignmentsAsync();

        var usersUnderManager = string.IsNullOrWhiteSpace(managerId)
            ? new List<CqUserUnderManagerDto>()
            : await _ADUsersDataAccess.GetUsersUnderManagerAsync(managerId);

        vm.AllUsers = allUsers
            .Select(u => new ADUserDTO(u))
            .ToList();

        vm.Managers = managers
            .Select(x => new CqManagerVM(x))
            .ToList();

        vm.SelectedManagerId = managerId;

        vm.UsersUnderManager = string.IsNullOrWhiteSpace(managerId)
            ? null
            : usersUnderManager
                .Select(x => new CqUserUnderManagerVM(x))
                .ToList();

        vm.Assessors = assessors
            .Select(x => new AssessorsDTO(x))
            .ToList();

        vm.OperatorAssignments = operatorAssignments
            .Select(x => new OperatorAssignmentsDTO(x))
            .ToList();

        var assignedOperatorIds = operatorAssignments
            .Where(x => !string.IsNullOrWhiteSpace(x.OperatorId))
            .Select(x => x.OperatorId.Trim())
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var availableOperatorsQuery = allUsers
            .Where(x => x.AccountEnabled == true)
            .Where(x => !string.IsNullOrWhiteSpace(x.EmployeeId))
            .Where(x => !string.IsNullOrWhiteSpace(x.ID.ToString()))
            .Where(x => !IsExcludedOperatorDepartment(x.Department))
            .Where(x => !assignedOperatorIds.Contains(x.ID.ToString().Trim()));

        if (!string.IsNullOrWhiteSpace(managerId))
        {
            var usersUnderManagerIds = usersUnderManager
                .Select(x => x.UserID.ToString().Trim())
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            availableOperatorsQuery = availableOperatorsQuery
                .Where(x => usersUnderManagerIds.Contains(x.ID.ToString().Trim()));
        }

        vm.AvailableOperators = availableOperatorsQuery
            .OrderBy(x => x.GivenName)
            .ThenBy(x => x.Surname)
            .Select(x => new ADUserDTO(x))
            .ToList();

        return vm;
    }

    private static bool IsExcludedOperatorDepartment(string? department)
    {
        if (string.IsNullOrWhiteSpace(department))
            return false;

        var value = department.Trim();

        if (value.Equals("IT", StringComparison.OrdinalIgnoreCase))
            return true;

        if (value.StartsWith("IT ", StringComparison.OrdinalIgnoreCase))
            return true;

        if (value.StartsWith("IT-", StringComparison.OrdinalIgnoreCase))
            return true;

        if (value.StartsWith("IT_", StringComparison.OrdinalIgnoreCase))
            return true;

        var blockedDepartmentTerms = new[]
        {
        "IT Infrastructure",
        "IT Development",
        "Development",
        "Developer",
        "Legal",
        "Team Leader",
        "Management",
        "Finance"
    };

        return blockedDepartmentTerms.Any(term =>
            value.Contains(term, StringComparison.OrdinalIgnoreCase));
    }




    public async Task<int> SaveAssignOperatorsAsync(int assessorId, List<string> operatorIds)
    {
        var user = _userSession.GetCurrentUserId().ToString();
        return await _CallQualityDataAccess.SaveAssignOperatorsAsync(assessorId, operatorIds, user);
    }



    public Task DeleteAssignmentAsync(int rowKey)
    {
        var user = _userSession.GetCurrentUserId().ToString();
        return _CallQualityDataAccess.DeleteAssignmentAsync(rowKey, user);
    }


    public async Task<int?> BulkUpdateSecondaryAssignmentsAsync(
        int assessorId, int? secondaryAssessorId, int[] assignmentRowKeys, DateOnly? start, DateOnly? end)
    {
        if (_userSession.GetCurrentUserId() is not Guid changedBy)
        {
            return null;
        }

        return await _CallQualityDataAccess.BulkUpdateSecondaryAssignmentsAsync(
            assessorId, secondaryAssessorId, assignmentRowKeys, start?.ToDateTime(TimeOnly.MinValue),
            end?.ToDateTime(TimeOnly.MinValue), changedBy.ToString());
    }

    public Task UpdateSecondaryAssignmentAsync(int rowKey, int? secondaryAssessorId, DateTime? start, DateTime? end)
    {
        var user = _userSession.GetCurrentUserId().ToString();
        return _CallQualityDataAccess.UpdateSecondaryAssignmentAsync(rowKey, secondaryAssessorId, start, end, user);
    }



    public Task UpdateAssignmentAsync(int rowKey, int assessorId, int? secondaryAssessorId, DateTime? start, DateTime? end)
    {
        var user = _userSession.GetCurrentUserId();
        return _CallQualityDataAccess.UpdateAssignmentAsync(
            rowKey,
            assessorId,
            secondaryAssessorId,
            start,
            end, user.ToString());
    }



    public string GetRubixUrl(string? pharmacyGroup, string? familyIdentifier)
    {
        if (string.IsNullOrWhiteSpace(pharmacyGroup) ||
            string.IsNullOrWhiteSpace(familyIdentifier))
        {
            return string.Empty;
        }

        var group = pharmacyGroup.Replace(" ", "").Replace("-", "");


        var configKey = group.Contains("Dischem", StringComparison.OrdinalIgnoreCase)
            ? "RubixURLs:DC"
            : group.Contains("PRP", StringComparison.OrdinalIgnoreCase)    // so the groupes are PRP PSP and CRM but only PRP has a rubix url so we will use that for all 3
                ? "RubixURLs:IND"
                : null;

        if (configKey is null)
        {
            return string.Empty;
        }

        var baseUrl = _configuration[configKey];

        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https"))
        {
            return string.Empty;
        }

        var url = new UriBuilder(uri)
        {
            Query = $"f={familyIdentifier.Trim()}"
        };
        return url.Uri.AbsoluteUri;
    }


}