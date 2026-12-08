using System;
using System.Linq;
using Microsoft.Maui.Controls.SourceGen;
using Xunit;

using static Microsoft.Maui.Controls.Xaml.UnitTests.SourceGen.SourceGeneratorDriver;

namespace Microsoft.Maui.Controls.Xaml.UnitTests.SourceGen;

public class SourceGenHintNameTests : SourceGenTestsBase
{
	[Fact]
	public void XamlPathsWithSeparatorsAndUnderscoresProduceDistinctHints()
	{
		var nested = XamlFile("Views/Foo.xaml", "Test.NestedPage");
		var flat = XamlFile("Views_Foo.xaml", "Test.FlatPage");
		var result = RunGenerator<XamlGenerator>(CreateMauiCompilation(), [nested, flat]);

		Assert.Empty(result.Diagnostics);
		var hints = result.Results.Single().GeneratedSources.Select(source => source.HintName).ToArray();
		Assert.Contains("Views_sFoo.xaml.sg.cs", hints);
		Assert.Contains("Views_uFoo.xaml.sg.cs", hints);
		Assert.Equal(hints.Length, hints.Distinct(StringComparer.Ordinal).Count());
	}

	[Fact]
	public void CssPathsWithSeparatorsAndUnderscoresProduceDistinctHints()
	{
		var nested = CssFile("Styles/Foo.css");
		var flat = CssFile("Styles_Foo.css");
		var result = RunGenerator<XamlGenerator>(CreateMauiCompilation(), [nested, flat]);

		Assert.Empty(result.Diagnostics);
		var hints = result.Results.Single().GeneratedSources.Select(source => source.HintName).ToArray();
		Assert.Contains("Styles_sFoo.css.sg.cs", hints);
		Assert.Contains("Styles_uFoo.css.sg.cs", hints);
		Assert.Equal(hints.Length, hints.Distinct(StringComparer.Ordinal).Count());
	}

	private static AdditionalFile XamlFile(string path, string className)
		=> new(
			ToAdditionalText(path, $$"""
			<ContentPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
			             xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
			             x:Class="{{className}}" />
			"""),
			Kind: "Xaml", RelativePath: path, TargetPath: path,
			ManifestResourceName: path, TargetFramework: "net11.0", NoWarn: "");

	private static AdditionalFile CssFile(string path)
		=> new(
			ToAdditionalText(path, "Label { color: red; }"),
			Kind: "Css", RelativePath: path, TargetPath: path,
			ManifestResourceName: path, TargetFramework: "net11.0", NoWarn: "");
}
