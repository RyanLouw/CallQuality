using CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;

namespace CallQuality.Models;

public sealed record HeaderKpiViewModel(
    IReadOnlyList<HourlyKpiCounts> Hours, bool IncludeReassessments)
{
    public int Assessments => Hours.Sum(hour => hour.Assessments);
    public int Reassessments => Hours.Sum(hour => hour.Reassessments);
    public int Trainings => Hours.Sum(hour => hour.Trainings);

    public string Describe(int assessments, int reassessments, int trainings) =>
        IncludeReassessments
            ? $"{assessments} assessments, {reassessments} reassessments, {trainings} training"
            : $"{assessments} assessments, {trainings} training";
}
