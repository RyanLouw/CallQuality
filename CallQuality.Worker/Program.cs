using System.Net.Mail;
using CallQuality.Worker;

var builder = Host.CreateApplicationBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("CallQualityDb");

builder.Services.AddOptions<RequiredTrainingEmailOptions>()
    .BindConfiguration("RequiredTrainingEmail")
    .Validate(options => !options.Enabled ||
        (!string.IsNullOrWhiteSpace(connectionString) &&
         options.MonitorFrom.HasValue &&
         MailAddress.TryCreate(options.ManagerEmail, out _) &&
         MailAddress.TryCreate(options.FromEmail, out _) &&
         !string.IsNullOrWhiteSpace(options.SmtpHost) &&
         options.SmtpPort is > 0 and <= 65535 &&
         options.PollMinutes > 0 &&
         options.WorkdayStart >= TimeSpan.Zero &&
         options.WorkdayEnd <= TimeSpan.FromDays(1) &&
         options.WorkdayEnd > options.WorkdayStart),
        "Configure the Call Quality connection, monitoring start date, working hours, SMTP and manager address before enabling alerts.")
    .ValidateOnStart();

builder.Services.AddSingleton(new OverdueAssessmentStore(connectionString ?? ""));
builder.Services.AddHostedService<RequiredTrainingEmailWorker>();

await builder.Build().RunAsync();
