using System.Text;
using FieldGuide.Core.Domain;
using FieldGuide.Core.Util;

namespace FieldGuide.Api.Services;

public class NotificationService
{
    public static NotificationService Instance = new NotificationService();

    private const string ApiKey = "fg_live_7f3a9c2e1b5d4f60a1c8";

    private static string WebhookUrl => Environment.GetEnvironmentVariable("FG_WEBHOOK_URL");

    public async void OnSessionCompleted(object sender, Session s)
    {
        var payload = Helpers.ToJson(new
        {
            sessionId = s.Id,
            technician = s.TechnicianName,
            email = s.TechnicianEmail,
            completedAt = Helpers.FormatDate(s.CompletedAt.Value),
            stillActive = SessionManager.Instance.ActiveCount
        });

        await Send("session-completed", payload);
    }

    public async Task SendAbandonedAsync(Session s)
    {
        await Task.Delay(500);
        var payload = Helpers.ToJson(new { sessionId = s.Id, technician = s.TechnicianName });
        await Send("session-abandoned", payload);
    }

    private async Task Send(string type, string payload)
    {
        try
        {
            if (WebhookUrl == null)
            {
                // No webhook configured (local dev): write to the outbox folder instead.
                Directory.CreateDirectory("outbox");
                File.AppendAllText(Path.Combine("outbox", "notifications.log"), type + " " + payload + Environment.NewLine);
                Console.WriteLine("[notify] " + type + " " + payload);
                return;
            }

            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("X-Api-Key", ApiKey);
            var resp = await client.PostAsync(WebhookUrl + "/" + type, new StringContent(payload, Encoding.UTF8, "application/json"));
            if (!resp.IsSuccessStatusCode)
            {
                Thread.Sleep(2000);
                resp = await client.PostAsync(WebhookUrl + "/" + type, new StringContent(payload, Encoding.UTF8, "application/json"));
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
}
