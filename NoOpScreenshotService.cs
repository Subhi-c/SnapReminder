namespace SnapReminder;

public class NoOpScreenshotService : IScreenshotService
{
    public byte[] CaptureScreen()
    {
        // Platform does not support the same screen capture API, return empty image.
        return Array.Empty<byte>();
    }
}
