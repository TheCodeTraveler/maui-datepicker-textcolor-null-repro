namespace Repro;

// What CI runs: one case in each app process
public static class AutomatedCase
{
	public static string? Name { get; set; } = Environment.GetEnvironmentVariable("REPRO_CASE");

	// Time for the script to take a picture
	static readonly TimeSpan pictureTime = TimeSpan.FromSeconds(5);

	public static ContentPage CreatePage(string caseName)
	{
		var datePicker = new DatePicker { Date = new DateTime(2026, 6, 15) };
		var timePicker = new TimePicker { Time = new TimeSpan(19, 5, 0) };

		switch (caseName)
		{
			case "DatePicker":
				return CreatePage(caseName, datePicker, RunSetToNull);
			case "TimePicker":
				return CreatePage(caseName, timePicker, RunSetToNull);
			case "DatePicker-Workaround":
				DatePickerTextColorWorkaround.Add();
				return CreatePage(caseName, datePicker, RunSetToNull);
			case "DatePicker-Style":
				datePicker.Style = new Style(typeof(DatePicker))
				{
					Setters = { new Setter { Property = DatePicker.TextColorProperty, Value = Colors.Blue } }
				};
				return CreatePage(caseName, datePicker, RunWithStyle);
			default:
				throw new InvalidOperationException($"Unknown case: {caseName}");
		}

		async Task RunSetToNull(View picker, Func<string, Task> report)
		{
			await report("never-set");

			SetTextColor(picker, Colors.Red);
			await report("red");

			SetTextColor(picker, null);
			await report("null");
		}

		async Task RunWithStyle(View picker, Func<string, Task> report)
		{
			await report("style");

			datePicker.TextColor = Colors.Red;
			await report("red");

			datePicker.ClearValue(DatePicker.TextColorProperty);
			await report("cleared");

			datePicker.TextColor = Colors.Red;
			await report("red-again");

			datePicker.TextColor = null;
			await report("null");
		}

		void SetTextColor(View picker, Color? color)
		{
			if (picker == datePicker)
			{
				datePicker.TextColor = color;
			}
			else
			{
				timePicker.TextColor = color;
			}
		}
	}

	static ContentPage CreatePage(string caseName, View picker, Func<View, Func<string, Task>, Task> runCase)
	{
		var page = new ContentPage
		{
			Content = new VerticalStackLayout { Padding = 40, Spacing = 12, Children = { new Label { Text = caseName }, picker } }
		};
		var hasRun = false;

		page.Loaded += async (_, _) =>
		{
			if (hasRun)
			{
				return;
			}

			hasRun = true;
			try
			{
				Log($"START maui={MauiVersion()} os={Environment.OSVersion.VersionString}");
				await runCase(picker, Report);
				Log("DONE");
			}
			catch (Exception e)
			{
				Log($"FAILED {e.ToString().ReplaceLineEndings(" | ")}");
			}
		};
		return page;

		async Task Report(string stage)
		{
			await Task.Delay(TimeSpan.FromSeconds(1));
			var textColor = (picker as DatePicker)?.TextColor ?? (picker as TimePicker)?.TextColor;
			Log($"stage={stage} TextColor={textColor?.ToArgbHex(true) ?? "null"} nativeTextColor={NativeTextColor.Read(picker)}");
			Log($"STEP {stage}");
			await Task.Delay(pictureTime);
		}

		void Log(string message)
		{
			var line = $"REPRO {caseName} {message}";
#if ANDROID
			Android.Util.Log.Info("REPRO", line);
#else
			Console.WriteLine(line);
#endif
		}
	}

	static string MauiVersion() =>
		System.Reflection.CustomAttributeExtensions.GetCustomAttribute<System.Reflection.AssemblyInformationalVersionAttribute>(typeof(DatePicker).Assembly)?.InformationalVersion ?? "unknown";
}
