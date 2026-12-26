namespace Repro;

// The page that you use by hand
public class ReproPage : ContentPage
{
	public ReproPage()
	{
		var datePicker = new DatePicker { Date = new DateTime(2026, 6, 15) };
		var timePicker = new TimePicker { Time = new TimeSpan(19, 5, 0) };
		var observed = new Label();

		var showError = new Button { Text = "Show error (TextColor = red)" };
		showError.Clicked += (_, _) => SetTextColor(Colors.Red);

		var clearError = new Button { Text = "Clear error (TextColor = null)" };
		clearError.Clicked += (_, _) => SetTextColor(null);

		Content = new ScrollView
		{
			Content = new VerticalStackLayout
			{
				Padding = 24,
				Spacing = 12,
				Children =
				{
					new Label { Text = "Tap \"Show error\", then \"Clear error\". Expected: both pickers go back to their first color." },
					new Label { Text = "DatePicker (bug)" },
					datePicker,
					new Label { Text = "TimePicker (control)" },
					timePicker,
					showError,
					clearError,
					observed
				}
			}
		};

		Loaded += (_, _) => ShowNativeColors();

		void SetTextColor(Color? color)
		{
			datePicker.TextColor = color;
			timePicker.TextColor = color;
			ShowNativeColors();
		}

		void ShowNativeColors() =>
			observed.Text = $"Observed native text color: DatePicker {NativeTextColor.Read(datePicker)}, TimePicker {NativeTextColor.Read(timePicker)}";
	}
}
