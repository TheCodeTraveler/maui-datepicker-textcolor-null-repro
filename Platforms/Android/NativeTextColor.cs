using System.Globalization;
using Android.Widget;
using AView = Android.Views.View;
using AViewGroup = Android.Views.ViewGroup;

namespace Repro;

static class NativeTextColor
{
	// #AARRGGBB
	public static string Read(View view) =>
		view.Handler?.PlatformView is AView platformView && FindEditText(platformView) is EditText editText
			? "#" + editText.CurrentTextColor.ToString("X8", CultureInfo.InvariantCulture)
			: "unknown";

	// With Material 3 the handler's view is a layout around the text field
	static EditText? FindEditText(AView view) => view switch
	{
		EditText editText => editText,
		AViewGroup group => Enumerable.Range(0, group.ChildCount)
			.Select(index => group.GetChildAt(index) is AView child ? FindEditText(child) : null)
			.FirstOrDefault(found => found is not null),
		_ => null
	};
}
