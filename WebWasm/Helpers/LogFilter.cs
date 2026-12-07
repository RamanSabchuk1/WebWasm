using System.Globalization;
using System.Text;

namespace WebWasm.Helpers;

/// <summary>
/// Фильтр журнала сервера и адрес запроса GET counts/logs. Until — местное время из поля «не позже», уходит в UTC и только
/// с первой страницей: дальше страницы идут по границе Id (before), которую вернул сервер.
/// </summary>
public sealed record LogFilter(
	IReadOnlyList<string> Levels,
	string? Status,
	string? Method,
	string? Text,
	string? PropertyKey,
	string? PropertyValue,
	bool OnlyExceptions,
	DateTime? UntilLocal,
	int Take)
{
	public static readonly string[] LevelOptions = ["Warning", "Error", "Fatal"];
	public static readonly string[] MethodOptions = ["GET", "POST", "PUT", "PATCH", "DELETE"];
	public static readonly int[] TakeOptions = [50, 100, 200];

	public static LogFilter Empty { get; } = new([], null, null, null, null, null, false, null, 50);

	/// <summary>Сервер смотрит не всю таблицу, а окно записей: страница бывает неполной, хотя старее есть совпадения.</summary>
	public bool IsFiltered => Levels.Count > 0 || Status is not null || Method is not null || Text is not null || PropertyKey is not null || OnlyExceptions;

	public string Url(long? before)
	{
		var query = new StringBuilder("Counts/logs?take=").Append(Take.ToString(CultureInfo.InvariantCulture));
		if (before is { } b)
		{
			Add(query, "before", b.ToString(CultureInfo.InvariantCulture));
		}
		else if (UntilLocal is { } until)
		{
			var utc = DateTime.SpecifyKind(until, DateTimeKind.Local).ToUniversalTime();
			Add(query, "until", utc.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
		}

		foreach (var level in Levels)
		{
			Add(query, "level", level);
		}

		Add(query, "status", Status);
		Add(query, "method", Method);
		Add(query, "text", Text);
		if (PropertyKey is not null)
		{
			Add(query, "propertyKey", PropertyKey);
			Add(query, "propertyValue", PropertyValue ?? string.Empty);
		}

		if (OnlyExceptions)
		{
			Add(query, "onlyExceptions", "true");
		}

		return query.ToString();
	}

	/// <summary>Пустые строки из полей формы — «фильтра нет».</summary>
	public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

	private static void Add(StringBuilder query, string name, string? value)
	{
		if (value is not null)
		{
			query.Append('&').Append(name).Append('=').Append(Uri.EscapeDataString(value));
		}
	}
}
