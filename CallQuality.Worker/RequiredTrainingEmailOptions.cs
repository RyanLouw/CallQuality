namespace CallQuality.Worker;

public sealed class RequiredTrainingEmailOptions
{
    public bool Enabled { get; set; }
    public DateOnly? MonitorFrom { get; set; }
    public TimeSpan WorkdayStart { get; set; } = TimeSpan.FromHours(8);
    public TimeSpan WorkdayEnd { get; set; } = TimeSpan.FromHours(16);
    public int PollMinutes { get; set; } = 5;
    public string ViewOperatorAssessmentURL { get; set; } = "";
    public string ManagerEmail { get; set; } = "";
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; } = 587;
    public bool SmtpEnableSsl { get; set; } = true;
    public string FromEmail { get; set; } = "";
    public string SmtpUsername { get; set; } = "";
    public string SmtpPassword { get; set; } = "";
    public string FromEmailPassword { get; set; } = "";
}
