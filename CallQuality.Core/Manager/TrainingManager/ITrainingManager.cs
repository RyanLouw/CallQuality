using CallQuality.Core.Manager.AssessmentsManager.Models;
using CallQuality.Core.Manager.TrainingManager.Models;
using Microsoft.AspNetCore.Http;

namespace CallQuality.Core.Manager.TrainingManager
{
    public interface ITrainingManager
    {
        Task<byte[]> ExportTraining();
        Task<List<UserAddVM>> GetFacilitatorDropdown();
        Task<List<UserAddVM.Group>> GetGroupsDropdown();
        Task<List<UserAddVM>> GetManagersAsync();
        List<DurationOption> GetTimeDurationOptions();
        Task<List<string>> GetTraineesByGroupIdAsync(string Groupid);
        Task<List<string>> GetTraineesByLeaderIdAsync(string leaderId);
        Task<TrainingDetailsPageVM?> GetTrainingDetailsAsync(Guid? userId);
        Task<TrainingVM> GetTrainingRegisterDataAsync();
        Task<string?> SaveTrainingRegisterAsync(TrainingDetailsPageVM model, IFormFileCollection? files);
    }
}
