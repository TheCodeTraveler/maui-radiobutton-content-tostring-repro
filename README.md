# maui-radiobutton-content-tostring-repro

In .NET MAUI on iOS and Mac Catalyst, a `RadioButton` shows no text when its `Content` is a number or an enum. The API docs say that it shows the `ToString()` text.

Issue: https://github.com/dotnet/maui/issues/42445

## Run it

```shell
dotnet run -c Release
```

It is a console app. It needs the .NET SDK 11.0.100 or a later 11.0 SDK (`global.json`), but no workload, device or emulator.

Run one scenario with `dotnet run -c Release -- bug`. The scenarios are `bug`, `control` and `workaround`. `bug` exits with 0 only when every result is exactly the wrong one in the table. The other scenarios exit with 0 only when every result is right. With no argument, all of them run.

## Expected and actual

| Scenario | Case | Expected | Actual on 10.0.130 and 11.0.20 |
|---|---|---|---|
| `bug` | Content is an int | text 5 | **text (none)** |
| `bug` | Content is a double | text 2.5 | **text (none)** |
| `bug` | Content is an enum | text Monday | **text (none)** |
| `bug` | A list of enum values with Content="{Binding}" | text Saturday, Sunday | **text (none), (none)** |
| `control` | Content is the string "5" | text 5 | text 5 |
| `control` | Content is the string "2.5" | text 2.5 | text 2.5 |
| `control` | Content is the string "Monday" | text Monday | text Monday |
| `workaround` | A list of enum values with Content="{Binding StringFormat='{0}'}" | text Saturday, Sunday | text Saturday, Sunday |

- iOS and Mac Catalyst show a `RadioButton` through `RadioButton.DefaultTemplate` when the app sets no other template ([`RadioButton.iOS.cs` L11-L12](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButton.iOS.cs#L11-L12)). The console app sets that template itself, so it runs the same code without a device.
- On an iOS 26.4 simulator with 11.0.20, `Content` 5 and an enum value showed the circle without text. Android showed the text. Mac Catalyst and Windows were not run.
- `control` is the same button with a string.
- `workaround`: `Content="{Binding StringFormat='{0}'}"`, or a string in the view model.

## Versions

- `Microsoft.Maui.Controls` 11.0.20 (the default) on `net11.0`
- [CI](.github/workflows/repro.yml) runs each scenario on 10.0.130 and 11.0.20
- .NET SDK 11.0.100
- Another version: `dotnet run -c Release -p:MauiVersion=10.0.130`

## Why it happens

At tag 11.0.20:

The converter returns anything that isn't a `View` or a `string` unchanged ([`ContentConverter.cs` L10-L25](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/ContentConverter.cs#L10-L25)), and `ContentPresenter.Content` accepts only a `View` ([`ContentPresenter.cs` L18](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/ContentPresenter.cs#L18)), so nothing is shown. The docs comment says that "For non-View types, the `ToString()` representation is displayed" ([`RadioButton.cs` L142](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButton.cs#L142)).

## Suggested fix

Show the `ToString()` text of anything else:

```diff
+++ b/src/Controls/src/Core/ContentConverter.cs
@@ -21,7 +21,7 @@
 				return ConvertToLabel(textContent, presenter);
 			}
 
-			return value;
+			return value is null ? null : ConvertToLabel(value.ToString(), presenter);
 		}
 
 		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
```

Tested by building .NET MAUI with [`proposed-fix.patch`](proposed-fix.patch), which also adds unit tests:

- With the change, every wrong result above becomes the expected one.
- The new unit tests for a number and an enum fail without the change. With it, all of `Controls.Core.UnitTests` passes: 6,840 tests on 11.0.20 and 10,008 on `main` (c508a27).
- It was not run on a device.
