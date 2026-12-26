using System.Globalization;
using UIKit;

namespace Repro;

static class NativeTextColor
{
	// #AARRGGBB, the same form as on Android
	public static string Read(View view)
	{
		if (view.Handler?.PlatformView is not UITextField { TextColor: UIColor color })
		{
			return "unknown";
		}

		color.GetRGBA(out var red, out var green, out var blue, out var alpha);
		return string.Create(CultureInfo.InvariantCulture, $"#{ToByte(alpha):X2}{ToByte(red):X2}{ToByte(green):X2}{ToByte(blue):X2}");

		static byte ToByte(nfloat component) => (byte)Math.Round((double)component * 255);
	}
}
