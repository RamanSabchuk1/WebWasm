namespace WebWasm.Localization;

public sealed partial class Texts
{
	public LogsTexts Logs => field ??= new(Language);
}

/// <summary>Logs page: server log entries with filters and pages. Log levels, messages and properties are data and stay as the server sends them.</summary>
public sealed class LogsTexts(Language language) : TextBase(language)
{
	public string Subtitle => T(
		"Предупреждения и ошибки сервера. Ответы API с кодами 2xx, 3xx, 400 и 401 в журнал не пишутся.",
		"Server warnings and errors. API responses with codes 2xx, 3xx, 400 and 401 are not logged.");
	public string Time => T("Время", "Time");
	public string Level => T("Уровень", "Level");
	public string Response => T("Ответ API", "API response");
	public string Message => T("Сообщение", "Message");
	public string CopyTemplate => T("Скопировать шаблон сообщения", "Copy the message template");
	public string ShowDetails => T("Показать свойства и ошибку", "Show properties and the exception");
	public string HideDetails => T("Скрыть подробности", "Hide details");
	public string Empty => T("В журнале нет записей", "No log entries");
	public string EmptyFiltered => T("В проверенных записях под фильтр ничего не подошло", "Nothing in the checked entries matches the filter");
	public string LoadFailed(string reason) => T($"Не удалось загрузить журнал: {reason}", $"Could not load the logs: {reason}");

	public string Filters => T("Фильтры", "Filters");
	public string ActiveFilters(int count) => T($"Включено фильтров: {count}", $"{count} filter(s) on");
	public string SelectLevel => T("Выберите уровень", "Select a level");
	public string RemoveFilter(string name) => T($"Убрать фильтр «{name}»", $"Remove the «{name}» filter");
	public string Status => T("Код ответа", "Response code");
	public string StatusPlaceholder => T("404 или 5xx", "404 or 5xx");
	public string Method => T("Метод", "Method");
	public string TextSearch => T("Текст в сообщении, ошибке или свойствах", "Text in the message, exception or properties");
	public string PropertyKey => T("Свойство", "Property");
	public string PropertyKeyPlaceholder => T("SourceContext, RequestPath…", "SourceContext, RequestPath…");
	public string PropertyValue => T("Значение свойства, точно", "Property value, exact");
	public string Until => T("Не позже", "Not later than");
	public string OnlyExceptions => T("Только с исключением", "Only with an exception");
	public string PageSize => T("На странице", "Per page");
	public string FilterHint(string window) => T(
		$"С фильтром сервер за один запрос проверяет не больше {window} записей подряд, чтобы журнал не нагружал базу. Если подошло меньше, чем помещается на страницу, нажмите «Искать дальше».",
		$"With a filter the server checks at most {window} consecutive entries per request so the log does not load the database. If fewer entries matched than fit on a page, press «Search further».");

	public string Newest => T("К последним", "Newest");
	public string Newer => T("Новее", "Newer");
	public string Older => T("Старее", "Older");
	public string SearchFurther => T("Искать дальше", "Search further");
	public string Range(string from, string to) => T($"Записи №{from}–{to}.", $"Entries #{from}–{to}.");
	public string Scanned(string from, string to, int found) => T(
		$"Проверены записи №{from}–{to}, подошло {found}.",
		$"Checked entries #{from}–{to}, {found} matched.");
	public string NoOlder => T("Старее записей нет.", "There are no older entries.");

	public string Properties => T("Свойства", "Properties");
	public string Exception => T("Исключение", "Exception");
	public string FilterByProperty(string key) => T($"Показать записи с таким же {key}", $"Show entries with the same {key}");
	public string NoProperties => T("Свойств нет", "No properties");
}
