using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace CallQuality.Worker;

public sealed class RequiredTrainingEmailWorker(
    OverdueAssessmentStore store,
    IOptions<RequiredTrainingEmailOptions> options,
    ILogger<RequiredTrainingEmailWorker> logger) : BackgroundService
{
    private readonly RequiredTrainingEmailOptions _settings = options.Value;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_settings.Enabled)
        {
            logger.LogInformation("Required Training emails are disabled.");
            return;
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Johannesburg");
        var workingHours = new WorkingHours(_settings.WorkdayStart, _settings.WorkdayEnd);
        var monitorFrom = _settings.MonitorFrom!.Value.ToDateTime(TimeOnly.MinValue);
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(_settings.PollMinutes));

        do
        {
            try
            {
                var now = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);
                if (workingHours.Contains(now))
                {
                    await SendOverdueAlertsAsync(now, monitorFrom, timeZone, workingHours, stoppingToken);
                }
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Required Training email poll failed.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task SendOverdueAlertsAsync(DateTime now, DateTime monitorFrom, TimeZoneInfo timeZone,
        WorkingHours workingHours, CancellationToken cancellationToken)
    {
        var cutoff = workingHours.Subtract(now, TimeSpan.FromHours(2));
        var candidates = (await store.GetCandidatesAsync(monitorFrom, cutoff, cancellationToken))
            .Where(candidate => workingHours.Contains(candidate.AssessedOn)).ToList();
        if (candidates.Count == 0)
        {
            return;
        }

        var agentNames = await store.GetAgentNamesAsync(cancellationToken);
        foreach (var assessment in candidates)
        {
            if (!workingHours.Contains(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone)))
            {
                break;
            }

            var claimId = Guid.NewGuid();
            if (!await store.TryClaimAsync(assessment.AssessmentId, claimId, cancellationToken))
            {
                continue;
            }

            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromMinutes(2));
                var agentName = Guid.TryParse(assessment.OperatorId, out var operatorId)
                    ? agentNames.GetValueOrDefault(operatorId)
                    : null;
                await SendEmailAsync(assessment, agentName, timeout.Token);
                if (await store.MarkSentAsync(assessment.AssessmentId, claimId, cancellationToken) != 1)
                {
                    logger.LogWarning("Required Training email sent for assessment {AssessmentId}, but the claim could not be confirmed.",
                        assessment.AssessmentId);
                }
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogError(ex, "Required Training email could not be confirmed for assessment {AssessmentId}.",
                    assessment.AssessmentId);
            }
        }
    }

    private async Task SendEmailAsync(OverdueAssessment assessment, string? agentName, CancellationToken cancellationToken)
    {
        var assessmentUrl = _settings.ViewOperatorAssessmentURL.TrimEnd('/') + "/" + assessment.AssessmentId;
        using var message = RequiredTrainingEmailMessage.Create(
            _settings.FromEmail, _settings.ManagerEmail, assessment, agentName, assessmentUrl);

        using var smtp = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
        {
            EnableSsl = _settings.SmtpEnableSsl,
            UseDefaultCredentials = false
        };
        var smtpPassword = string.IsNullOrWhiteSpace(_settings.SmtpPassword)
            ? _settings.FromEmailPassword
            : _settings.SmtpPassword;
        if (!string.IsNullOrWhiteSpace(smtpPassword))
        {
            var smtpUsername = string.IsNullOrWhiteSpace(_settings.SmtpUsername)
                ? _settings.FromEmail
                : _settings.SmtpUsername;
            smtp.Credentials = new NetworkCredential(smtpUsername, smtpPassword);
        }

        await smtp.SendMailAsync(message, cancellationToken);
    }
}
