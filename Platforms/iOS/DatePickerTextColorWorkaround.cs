using System.Runtime.CompilerServices;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using UIKit;

namespace Repro;

// Keeps the native color before .NET MAUI changes it, and puts it back when TextColor is null
static class DatePickerTextColorWorkaround
{
	static readonly ConditionalWeakTable<UITextField, UIColor> originalTextColors = new();

	public static void Add() =>
		DatePickerHandler.Mapper.PrependToMapping(nameof(IDatePicker.TextColor), static (handler, datePicker) =>
		{
			UITextField textField = handler.PlatformView;

			if (datePicker.TextColor is not null)
			{
				originalTextColors.GetValue(textField, static field => field.TextColor ?? UIColor.Label);
			}
			else if (originalTextColors.TryGetValue(textField, out var originalTextColor))
			{
				textField.TextColor = originalTextColor;
			}
		});
}
