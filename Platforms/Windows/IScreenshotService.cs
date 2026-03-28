// Windows-specific platform folder only; the shared interface is in the project root.
// This file does not define the interface to avoid duplicate definitions across TFMs.

#if WINDOWS
namespace SnapReminder
{
    // No additional declarations; implementation lives in ScreenshotService.cs
}
#endif