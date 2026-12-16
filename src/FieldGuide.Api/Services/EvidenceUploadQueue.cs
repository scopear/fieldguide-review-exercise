namespace FieldGuide.Api.Services;

// Moves evidence photos to long-term storage in the background so the request can return quickly.
public static class EvidenceUploadQueue
{
    private static Queue<string> _queue = new Queue<string>();
    private static bool _running;

    private static string StorageUrl => Environment.GetEnvironmentVariable("FG_STORAGE_URL");

    public static void Enqueue(string path)
    {
        _queue.Enqueue(path);
    }

    public static void Start()
    {
        _running = true;
        Task.Run(async () =>
        {
            while (_running)
            {
                if (_queue.Count > 0)
                {
                    var path = _queue.Dequeue();
                    try
                    {
                        await UploadAsync(path);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("upload failed: " + ex.Message);
                    }
                }
                Thread.Sleep(100);
            }
        });
    }

    public static void Stop()
    {
        _running = false;
    }

    private static async Task UploadAsync(string path)
    {
        if (StorageUrl == null)
        {
            // Local dev: "upload" by moving the file into an uploaded/ folder next to it.
            var uploaded = Path.Combine(Path.GetDirectoryName(path), "uploaded");
            Directory.CreateDirectory(uploaded);
            File.Move(path, Path.Combine(uploaded, Path.GetFileName(path)), overwrite: true);
            return;
        }

        var client = new HttpClient();
        var bytes = File.ReadAllBytes(path);
        var resp = await client.PostAsync(StorageUrl + "/" + Path.GetFileName(path), new ByteArrayContent(bytes));
        resp.EnsureSuccessStatusCode();
        File.Delete(path);
    }
}
