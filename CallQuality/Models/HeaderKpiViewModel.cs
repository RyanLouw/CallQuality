using CallQuality.Core.DataAccess.CallQualityDataAccess.CQ;

namespace CallQuality.Models;

public sealed record HeaderKpiViewModel(
    DateTimeOffset HourStart, HourlyKpiCounts Counts, bool IncludeReassessments);
