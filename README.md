# .NET MAUI: `DatePicker` keeps the old text color after `TextColor = null` on Android and iOS

```csharp
datePicker.TextColor = Colors.Red;
datePicker.TextColor = null; // the date stays red
```

`TimePicker` goes back to its default color.

Reported as https://github.com/dotnet/maui/issues/42476.

## Run it

You need the .NET SDK 11.0.100 or a later 11.0.1xx.

```sh
dotnet workload install maui-android --version 11.0.100.1
dotnet build -t:Run -f net11.0-android
```

On a Mac with Xcode 27.2, for the iOS simulator:

```sh
dotnet workload install maui-ios --version 11.0.100.1
dotnet build -t:Run -f net11.0-ios
```

Add `-p:UseMaterial3=true` for Material 3 on Android.

Tap "Show error (TextColor = red)", then "Clear error (TextColor = null)".

## Expected and actual

| Picker | Expected after `null` | Actual |
| --- | --- | --- |
| `DatePicker` | Its default color | Red |
| `TimePicker` (control) | Its default color | Its default color |

## Workaround

[Android](Platforms/Android/DatePickerTextColorWorkaround.cs) and [iOS](Platforms/iOS/DatePickerTextColorWorkaround.cs): a handler mapping keeps the native color before .NET MAUI changes it, and puts it back for `null`. Call `DatePickerTextColorWorkaround.Add()` once, before the first page is created. The page you use by hand doesn't call it, so it shows the bug.

Or give the picker its normal color in a `Style`, and use `ClearValue(DatePicker.TextColorProperty)` instead of `null`.

## Automated run

The workflow runs on an iOS 27.2 simulator and on an Android API 36 emulator, with Material 2 and Material 3. It starts the app once per case. The app sets the colors from code, logs the native text color and waits for a picture.

| Case | What it does | The run fails unless |
| --- | --- | --- |
| `DatePicker` | red, then `null` | it stays red (bug) |
| `TimePicker` | red, then `null` | it goes back to its first color (control) |
| `DatePicker-Workaround` | the same as `DatePicker`, with the workaround | it goes back to its first color (fix) |
| `DatePicker-Style` | a `Style` sets blue; red, `ClearValue`, red, `null` | `ClearValue` gives blue (control), and `null` stays red (bug) |

`ci/check.sh` checks these. Each job uploads its logs and pictures; `facts.txt` holds the app's lines.

## Versions

- Microsoft.Maui.Controls 11.0.20, workload set 11.0.100.1
- .NET SDK: 11.0.101 in the automated run
- Xcode 27.2, on GitHub's `xcode-27` macOS runner
