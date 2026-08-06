namespace SnapReminder;

using System.Timers;

public partial class MainPage : ContentPage
{
	IScreenshotService screenshotService;
	List<ReminderItem> reminders = new List<ReminderItem>();
	Timer timer;
	string lastCapturedImagePath;

	public MainPage(IScreenshotService service)
	{
		InitializeComponent();
		screenshotService = service;
		timer = new Timer(30001); // check every 30 sec
		timer.Elapsed += CheckReminders;
		timer.Start();
	}
	private async void OnCaptureScreenshotClicked(object sender, EventArgs e)
	{
		var imageBytes = screenshotService.CaptureScreen();

		if (imageBytes == null || imageBytes.Length == 0)
		{
			await DisplayAlert("Screenshot", "Unable to capture screen on this platform yet.", "OK");
			previewImage.Source = null;
			return;
		}

		previewImage.Source = ImageSource.FromStream(() => new MemoryStream(imageBytes));
		string fileName = $"screenshot_{DateTime.Now.Ticks}.png";
		string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);

		File.WriteAllBytes(filePath, imageBytes);

		// Show preview
		previewImage.Source = ImageSource.FromFile(filePath);

		// Store path (important)
		lastCapturedImagePath = filePath;
	}
	private async void OnSetReminderClicked(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(noteEntry.Text))
		{
			await DisplayAlert("Error", "Please enter a reminder note", "OK");
			return;
		}

		var time = timePicker.Time ?? TimeSpan.Zero;

		// Use the null-coalescing operator to provide a default if Date is null
		DateTime selectedDateTime = (datePicker.Date ?? DateTime.Today) + time;

		if (selectedDateTime <= DateTime.Now)
		{
			await DisplayAlert("Error", "Please select a future date and time", "OK");
			return;
		}

		reminders.Add(new ReminderItem
		{
			Note = noteEntry.Text,
			Time = selectedDateTime,
			ImagePath = lastCapturedImagePath
		});
		await DisplayAlert("Success", "Reminder set successfully", "OK");
	}

	private void CheckReminders(object sender, ElapsedEventArgs e)
	{
		var due = reminders
			.Where(r => r.Time <= DateTime.Now)
			.ToList();

		foreach (var item in due)
		{
			MainThread.BeginInvokeOnMainThread(async () =>
{
	if (!string.IsNullOrEmpty(item.ImagePath))
	{
		var img = new Image
		{
			Source = ImageSource.FromFile(item.ImagePath),
			HeightRequest = 200
		};

		var layout = new VerticalStackLayout
		{
			Children =
			{
				new Label { Text = item.Note },
				img
			}
		};

		await Navigation.PushModalAsync(new ContentPage
		{
			Content = layout
		});
	}
	else
	{
		await DisplayAlert("Reminder", item.Note, "OK");
	}
});

			reminders.Remove(item);
		}
	}
}

public class ReminderItem
{
	public string? Note { get; set; }
	public DateTime Time { get; set; }
	public string? ImagePath { get; set; }
}
