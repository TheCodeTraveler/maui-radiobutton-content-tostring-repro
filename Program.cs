using System.Globalization;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Xaml;

// ToString() of the double must print 2.5 on every machine
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
ScenarioRunner.UseInlineDispatcher();

return ScenarioRunner.Run(args,
[
	new("bug", ShowsBug: true,
	[
		new("Content is an int", "text 5", () => GetShownText(5), "text (none)"),
		new("Content is a double", "text 2.5", () => GetShownText(2.5), "text (none)"),
		new("Content is an enum", "text Monday", () => GetShownText(DayOfWeek.Monday), "text (none)"),
		new("A list of enum values with Content=\"{Binding}\"", "text Saturday, Sunday", () => GetListText("{Binding}"), "text (none), (none)"),
	]),
	new("control", ShowsBug: false,
	[
		new("Content is the string \"5\"", "text 5", () => GetShownText("5")),
		new("Content is the string \"2.5\"", "text 2.5", () => GetShownText("2.5")),
		new("Content is the string \"Monday\"", "text Monday", () => GetShownText("Monday")),
	]),
	new("workaround", ShowsBug: false,
	[
		new("A list of enum values with Content=\"{Binding StringFormat='{0}'}\"", "text Saturday, Sunday", () => GetListText("{Binding StringFormat='{0}'}")),
	]),
]);

// The template that iOS and Mac Catalyst use when the app sets no other
static string GetShownText(object content) =>
	$"text {GetLabelText(new RadioButton { Content = content, ControlTemplate = RadioButton.DefaultTemplate })}";

static string GetListText(string contentBinding)
{
	var page = new ContentPage { BindingContext = new Calendar() };
	page.LoadFromXaml($$"""
		<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui" xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
			<VerticalStackLayout BindableLayout.ItemsSource="{Binding Weekend}">
				<BindableLayout.ItemTemplate>
					<DataTemplate>
						<RadioButton Content="{{contentBinding}}" Value="{Binding}" ControlTemplate="{x:Static RadioButton.DefaultTemplate}" />
					</DataTemplate>
				</BindableLayout.ItemTemplate>
			</VerticalStackLayout>
		</ContentPage>
		""");
	return $"text {string.Join(", ", ((VerticalStackLayout)page.Content).Children.Cast<RadioButton>().Select(GetLabelText))}";
}

static string GetLabelText(RadioButton radioButton) =>
	radioButton.GetVisualTreeDescendants().OfType<Label>().FirstOrDefault()?.Text ?? "(none)";

sealed class Calendar
{
	public DayOfWeek[] Weekend { get; } = [DayOfWeek.Saturday, DayOfWeek.Sunday];
}
