# Call Quality overdue training email worker

This service runs separately from the website. Apply
[RequiredTrainingEmailAlert.sql](../Database/RequiredTrainingEmailAlert.sql) to the
Call Quality database. The database also needs the Required Training
`dbo.AssessmentTrainingLink` table, and the Training Register flow must populate
its `TrainingId` when training is given. The worker uses this link to confirm
training. It cannot determine whether an unlinked or manually recorded register
covered an assessment.

## Configuration

Set these environment variables for the worker. Keep the connection string and
SMTP password in deployment secrets.

| Variable | Value |
| --- | --- |
| `ConnectionStrings__CallQualityDb` | Call Quality database connection string |
| `RequiredTrainingEmail__MonitorFrom` | First assessment date to monitor, in `yyyy-MM-dd` format |
| `RequiredTrainingEmail__ManagerEmail` | Manager address or distribution list |
| `RequiredTrainingEmail__SmtpHost` | SMTP relay host |
| `RequiredTrainingEmail__FromEmail` | Approved sender address |
| `RequiredTrainingEmail__SmtpUsername` | SMTP login, when required. Defaults to the sender address. |
| `RequiredTrainingEmail__SmtpPassword` | SMTP password, when required. Supply it as a deployment secret. |
| `RequiredTrainingEmail__Enabled` | Set to `true` after deployment and configuration |

The worker reads these values from .NET configuration. Supply actual values through
your deployment configuration. The worker does not resolve Central Config placeholders.

Run locally with `dotnet run --project CallQuality.Worker`.

The worker polls every five minutes during 08:00–16:00 South African time,
Monday to Friday. The start and end are configurable. Public holidays follow
the weekday schedule. It considers assessments made during those hours with a
missed original answer and no confirmed training. The two-hour clock pauses
outside the working window. For example, a Friday assessment at 15:00 is due
Monday at 09:00 under the default schedule.

The worker claims each assessment before sending so parallel instances do not
normally send the same alert. A failed attempt can be retried after 15 minutes.
If SMTP accepts an email and the database confirmation fails, a retry can
deliver a duplicate.
