namespace CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;

public sealed class HourlyKpiCounts
{
    public int HourOfDay { get; set; }
    public int Assessments { get; set; }
    public int Reassessments { get; set; }
    public int Trainings { get; set; }
}
