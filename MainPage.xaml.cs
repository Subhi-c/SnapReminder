namespace SnapReminder;

using System.Timers;

public partial class MainPage : ContentPage
{
	List<ReminderItem> reminders = new List<ReminderItem>();
	Timer timer;

	public MainPage()
	{
		InitializeComponent();

		timer = new Timer(30000); // check every 30 sec
		timer.Elapsed += CheckReminders;
		timer.Start();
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
			Time = selectedDateTime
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
				await DisplayAlertAsync("Reminder", item.Note, "OK");
			});

			reminders.Remove(item);
		}
	}
}

public class ReminderItem
{
	public string? Note { get; set; }
	public DateTime Time { get; set; }
}
