using System.Runtime.CompilerServices;
using Android.Content.Res;
using Android.Widget;
using Microsoft.Maui.Handlers;

namespace Repro;

// Keeps the native colors before .NET MAUI changes them, and puts them back when TextColor is null
static class DatePickerTextColorWorkaround
{
	static readonly ConditionalWeakTable<TextView, ColorStateList> originalTextColors = new();

	public static void Add()
	{
		// Material 2
		DatePickerHandler.Mapper.PrependToMapping(nameof(IDatePicker.TextColor), static (handler, datePicker) =>
			KeepOrRestore(handler.PlatformView, datePicker));

		// Material 3 has its own handler
		DatePickerHandler2.Mapper.PrependToMapping(nameof(IDatePicker.TextColor), static (handler, datePicker) =>
		{
			if (handler.PlatformView.InputEditText is TextView textView)
			{
				KeepOrRestore(textView, datePicker);
			}
		});
	}

	static void KeepOrRestore(TextView textView, IDatePicker datePicker)
	{
		if (datePicker.TextColor is null)
		{
			if (originalTextColors.TryGetValue(textView, out var originalColors))
			{
				textView.SetTextColor(originalColors);
			}
		}
		else if (textView.TextColors is ColorStateList currentTextColors)
		{
			originalTextColors.GetValue(textView, _ => currentTextColors);
		}
	}
}
