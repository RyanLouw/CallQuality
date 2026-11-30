using System.Net;
using System.Net.Mail;
using System.Text;

namespace CallQuality.Worker;

internal static class RequiredTrainingEmailMessage
{
    public static MailMessage Create(string from, string to, OverdueAssessment assessment,
        string? agentName, string assessmentUrl)
    {
        var rows = new StringBuilder();
        AppendRow(rows, "Agent", agentName ?? "Unavailable");
        AppendRow(rows, "Extension", assessment.Extension);
        AppendRow(rows, "Assessment ID", assessment.AssessmentId.ToString());
        AppendRow(rows, "Assessed by", assessment.Assessor);
        AppendRow(rows, "Completed", $"{assessment.AssessedOn:dd MMM yyyy, HH:mm} SAST");
        AppendRow(rows, "Assessment points", assessment.Score?.ToString());
        AppendRow(rows, "Call pharmacy", assessment.Pharmacy);
        AppendRow(rows, "Order pharmacy", assessment.OrderPharmacy);

        return new MailMessage(from, to)
        {
            Subject = $"Required Training overdue | Assessment #{assessment.AssessmentId}",
            IsBodyHtml = true,
            Body = $"""
                <!doctype html>
                <html lang="en">
                <body style="font-family:Arial,sans-serif;color:#172337;background:#f4f6fa;padding:24px">
                  <div style="max-width:600px;margin:0 auto;background:#fff;padding:24px;border:1px solid #dce3ed">
                    <h1 style="font-size:24px;margin:0 0 12px;color:#16345a">Required Training overdue</h1>
                    <p>An assessment with missed questions still has no confirmed training after two working hours.</p>
                    <table style="width:100%;border-collapse:collapse">{rows}</table>
                    <p style="margin:24px 0">
                      <a href="{WebUtility.HtmlEncode(assessmentUrl)}" style="background:#184f88;color:#fff;padding:12px 16px;text-decoration:none">View assessment</a>
                    </p>
                    <p>Open <strong>Training Register → Required Training</strong> in Call Quality to arrange training.</p>
                  </div>
                </body>
                </html>
                """
        };
    }

    private static void AppendRow(StringBuilder rows, string label, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            rows.Append($"""
                <tr><th scope="row" style="text-align:left;padding:8px;border-bottom:1px solid #dce3ed">{label}</th><td style="padding:8px;border-bottom:1px solid #dce3ed">{WebUtility.HtmlEncode(value)}</td></tr>
                """);
        }
    }
}
