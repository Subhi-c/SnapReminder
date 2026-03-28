#if WINDOWS
using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.Maui.Devices;

namespace SnapReminder;

public class ScreenshotService : IScreenshotService
{
    public byte[] CaptureScreen()
    {
        try
        {
            var mainDisplay = DeviceDisplay.MainDisplayInfo;
            int width = (int)mainDisplay.Width;
            int height = (int)mainDisplay.Height;

            if (width <= 0 || height <= 0)
                return Array.Empty<byte>();

            using var bitmap = new Bitmap(width, height);
            using var g = System.Drawing.Graphics.FromImage(bitmap);
            g.CopyFromScreen(0, 0, 0, 0, new System.Drawing.Size(width, height));

            using var ms = new MemoryStream();
            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }
        catch
        {
            return Array.Empty<byte>();
        }
    }
}
#endif