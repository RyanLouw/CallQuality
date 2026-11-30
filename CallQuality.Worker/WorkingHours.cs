namespace CallQuality.Worker;

internal sealed class WorkingHours(TimeSpan start, TimeSpan end)
{
    public bool Contains(DateTime localTime) =>
        localTime.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday) &&
        localTime.TimeOfDay >= start && localTime.TimeOfDay < end;

    public DateTime Subtract(DateTime localTime, TimeSpan duration)
    {
        var available = localTime.TimeOfDay - start;
        while (duration > available)
        {
            duration -= available;
            var previousDay = localTime.Date.AddDays(-1);
            while (previousDay.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                previousDay = previousDay.AddDays(-1);
            }

            localTime = previousDay + end;
            available = end - start;
        }

        return localTime - duration;
    }
}
