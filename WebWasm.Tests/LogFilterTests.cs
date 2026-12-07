using System.Globalization;
using WebWasm.Helpers;

namespace WebWasm.Tests;

public class LogFilterTests
{
	[Fact]
	public void Url_Empty_OnlyTake()
	{
		Assert.Equal("Counts/logs?take=50", LogFilter.Empty.Url(null));
	}

	// Значения уходят экранированными; уровни — повторяющимся параметром, как его читает Minimal API (string[]).
	[Fact]
	public void Url_AllFilters_Escaped()
	{
		var filter = new LogFilter(["Error", "Fatal"], "5xx", "POST", "a&b c", "RequestPath", "/orders?id=1", true, null, 100);

		Assert.Equal(
			"Counts/logs?take=100&level=Error&level=Fatal&status=5xx&method=POST&text=a%26b%20c&propertyKey=RequestPath&propertyValue=%2Forders%3Fid%3D1&onlyExceptions=true",
			filter.Url(null));
		Assert.True(filter.IsFiltered);
	}

	// Время «не позже» — только у первой страницы и в UTC; дальше страница задаётся границей before.
	[Fact]
	public void Url_Until_OnlyOnFirstPage()
	{
		var local = new DateTime(2026, 12, 7, 10, 30, 0);
		var filter = LogFilter.Empty with { UntilLocal = local };
		var utc = DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();

		Assert.Equal($"Counts/logs?take=50&until={Uri.EscapeDataString(utc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture))}", filter.Url(null));
		Assert.Equal("Counts/logs?take=50&before=123", filter.Url(123));
		Assert.False(filter.IsFiltered);
	}

	[Theory]
	[InlineData(null, null)]
	[InlineData("  ", null)]
	[InlineData(" 404 ", "404")]
	public void Clean_BlankIsNoFilter(string? value, string? expected)
	{
		Assert.Equal(expected, LogFilter.Clean(value));
	}
}
