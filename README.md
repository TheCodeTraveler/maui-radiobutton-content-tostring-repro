# maui-radiobutton-content-tostring-repro

In .NET MAUI on iOS and Mac Catalyst, a `RadioButton` shows no text when `Content` is a number or an enum. The API docs promise the `ToString()` text.

Issue: not filed yet

## Run it

```shell
dotnet run -c Release
```

It needs the .NET SDK 11.0.100 or a later 11.0 SDK (`global.json`), but no workload, device or emulator. It is a console app.

Run one scenario with `dotnet run -c Release -- bug`. The scenarios are `bug`, `control` and `workaround`. `bug` exits with 0 only when every result is wrong. The other scenarios exit with 0 only when every result is right. With no argument, all of them run.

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

- iOS and Mac Catalyst always show a `RadioButton` through `RadioButton.DefaultTemplate`. The console app sets that template, so it runs the same code without a device. We also saw the missing text on an iOS simulator with 11.0.20. Mac Catalyst was not run.
- `control` is the same button with a string.
- `workaround`: `Content="{Binding StringFormat='{0}'}"`, or expose a string in the view model.

## Versions

- `Microsoft.Maui.Controls` 11.0.20 (the default) on `net11.0`
- [CI](.github/workflows/repro.yml) runs each scenario on 10.0.130 and 11.0.20
- .NET SDK 11.0.100
- Another version: `dotnet run -c Release -p:MauiVersion=10.0.130`

## Why it happens

At tag 11.0.20:

The converter returns anything that isn't a `View` or a `string` unchanged ([`ContentConverter.cs` L10-L25](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/ContentConverter.cs#L10-L25)), and `ContentPresenter.Content` accepts only a `View`. The docs comment says that [the `ToString()` representation is displayed](https://github.com/dotnet/maui/blob/85a476d96bf7ec229fc2101ac8eb7e57fa7cf806/src/Controls/src/Core/RadioButton/RadioButton.cs#L137-L143).

## Suggested fix

Not built into .NET MAUI and not tested.

```diff
-return value;
+return value is null ? null : ConvertToLabel(value.ToString(), presenter);
```
