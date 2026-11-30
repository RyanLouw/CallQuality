using System.Net.Mail;
using CallQuality.Worker;
using HW.CentralConfig.Package.Core;
using Microsoft.AspNetCore.Builder;

var builder = Host.CreateApplicationBuilder(args);
const string passwordKey = "RequiredTrainingEmail:SmtpPassword";

if (builder.Configuration.GetValue<bool>("RequiredTrainingEmail:Enabled") &&
    builder.Configuration[passwordKey]?.StartsWith("#centralconfig.", StringComparison.OrdinalIgnoreCase) == true)
{
    var centralConfig = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = builder.Environment.ContentRootPath,
        EnvironmentName = builder.Environment.EnvironmentName
    });
    await centralConfig.AddCentralConfigAsync();

    var smtpPassword = centralConfig.Configuration[passwordKey];
    if (string.IsNullOrWhiteSpace(smtpPassword) ||
        smtpPassword.StartsWith("#centralconfig.", StringComparison.OrdinalIgnoreCase))
    {
        throw new InvalidOperationException("Central Config did not resolve the worker's SMTP password.");
    }

    builder.Configuration[passwordKey] = smtpPassword;
}

var connectionString = builder.Configuration.GetConnectionString("CallQualityDb");

builder.Services.AddOptions<RequiredTrainingEmailOptions>()
    .BindConfiguration("RequiredTrainingEmail")
    .Validate(options => !options.Enabled ||
        (!string.IsNullOrWhiteSpace(connectionString) &&
         options.MonitorFrom.HasValue &&
         Uri.TryCreate(options.ViewOperatorAssessmentURL, UriKind.Absolute, out var assessmentUrl) &&
         assessmentUrl.Scheme is "http" or "https" &&
         string.IsNullOrEmpty(assessmentUrl.Query) && string.IsNullOrEmpty(assessmentUrl.Fragment) &&
         MailAddress.TryCreate(options.ManagerEmail, out _) &&
         MailAddress.TryCreate(options.FromEmail, out _) &&
         !string.IsNullOrWhiteSpace(options.SmtpHost) &&
         options.SmtpPort is > 0 and <= 65535 &&
         options.PollMinutes > 0 &&
         options.WorkdayStart >= TimeSpan.Zero &&
         options.WorkdayEnd <= TimeSpan.FromDays(1) &&
         options.WorkdayEnd > options.WorkdayStart),
        "Configure the Call Quality connection, monitoring start date, working hours, assessment URL, SMTP and manager address before enabling alerts.")
    .ValidateOnStart();

builder.Services.AddSingleton(new OverdueAssessmentStore(connectionString ?? ""));
builder.Services.AddHostedService<RequiredTrainingEmailWorker>();

await builder.Build().RunAsync();
