using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using WebWasm.Helpers;
using WebWasm.Models;
using WebWasm.Services;

namespace WebWasm.Pages;

/// <summary>
/// Журнал сервера: страницы по границе Id (before) без номеров страниц, фильтры по уровню, коду ответа, методу, тексту,
/// свойству и времени. «Новее» возвращает к уже открытой странице по стеку границ.
/// </summary>
public partial class Logs
{
	[Inject] private ApiClient ApiClient { get; set; } = default!;
	[Inject] private LoadingService LoadingService { get; set; } = default!;
	[Inject] private ToastService ToastService { get; set; } = default!;
	[Inject] private IJSRuntime JSRuntime { get; set; } = default!;

	private LogPage? _page;
	private LogFilter _filter = LogFilter.Empty;
	private long? _before;
	private readonly Stack<long?> _newer = new();
	private readonly HashSet<long> _expanded = [];

	// Поля фильтра, как на странице Users: применяются сразу, текстовые — по Enter или уходу из поля.
	private bool _showFilters;
	private readonly HashSet<string> _levels = [];
	private string? _status;
	private string? _method;
	private string? _text;
	private string? _propertyKey;
	private string? _propertyValue;
	private bool _onlyExceptions;
	private DateTime? _until;
	private int _take = LogFilter.Empty.Take;

	private LogEntry[] Items => _page?.Items ?? [];

	protected override Task OnInitializedAsync() => Load(null);

	private async Task Load(long? before)
	{
		await LoadingService.Run(ToastService, async () =>
		{
			_page = await ApiClient.Get<LogPage>(_filter.Url(before));
			_before = before;
			_expanded.Clear();
		}, T.Logs.LoadFailed);
	}

	private async Task Apply()
	{
		// Свойство ищется, когда заданы и имя, и значение: иначе уход из поля имени искал бы пустое значение.
		var propertyKey = LogFilter.Clean(_propertyKey);
		var propertyValue = string.IsNullOrEmpty(_propertyValue) ? null : _propertyValue;
		var withProperty = propertyKey is not null && propertyValue is not null;
		_filter = new LogFilter(
			[.. LogFilter.LevelOptions.Where(_levels.Contains)],
			LogFilter.Clean(_status),
			LogFilter.Clean(_method),
			LogFilter.Clean(_text),
			withProperty ? propertyKey : null,
			withProperty ? propertyValue : null,
			_onlyExceptions,
			_until,
			_take);
		_newer.Clear();
		await Load(null);
	}

	private async Task Reset()
	{
		_levels.Clear();
		_status = _method = _text = _propertyKey = _propertyValue = null;
		_onlyExceptions = false;
		_until = null;
		await Apply();
	}

	private async Task AddLevel(ChangeEventArgs e)
	{
		if (e.Value?.ToString() is { } level && LogFilter.LevelOptions.Contains(level) && _levels.Add(level))
		{
			await Apply();
		}
	}

	private async Task RemoveLevel(string level)
	{
		_levels.Remove(level);
		await Apply();
	}

	private async Task FilterByProperty(LogProperty property)
	{
		_propertyKey = property.Key;
		_propertyValue = property.Value;
		_showFilters = true;
		await Apply();
	}

	/// <summary>Сколько фильтров включено, как считает страница Users: каждый уровень отдельно, поиск — тоже фильтр.</summary>
	private int ActiveFilterCount =>
		_filter.Levels.Count
		+ (_filter.Status is null ? 0 : 1)
		+ (_filter.Method is null ? 0 : 1)
		+ (_filter.Text is null ? 0 : 1)
		+ (_filter.PropertyKey is null ? 0 : 1)
		+ (_filter.UntilLocal is null ? 0 : 1)
		+ (_filter.OnlyExceptions ? 1 : 0);

	private async Task Older()
	{
		if (_page?.NextBefore is not { } next)
		{
			return;
		}

		_newer.Push(_before);
		await Load(next);
	}

	private async Task Newer()
	{
		if (_newer.Count > 0)
		{
			await Load(_newer.Pop());
		}
	}

	private async Task Newest()
	{
		_newer.Clear();
		await Load(null);
	}

	private void ToggleExpand(LogEntry item)
	{
		if (!_expanded.Remove(item.Id))
		{
			_expanded.Add(item.Id);
		}
	}

	private Task CopyToClipboard(string text) => JSRuntime.CopyToClipboard(ToastService, text, T.Common.Copied, T.Common.CopyFailed);

	private static string? PropertyOf(LogEntry item, string key) => item.Properties.FirstOrDefault(p => p.Key == key)?.Value;

	/// <summary>Код ответа API у записи запроса и цвет его класса: 5xx — ошибка, 4xx — предупреждение.</summary>
	private static (string Text, Tone Tone)? ResponseOf(LogEntry item) => PropertyOf(item, "StatusCode") is { } code
		? ($"{code} {PropertyOf(item, "RequestMethod")}".Trim(), code.StartsWith('5') ? Tone.Danger : code.StartsWith('4') ? Tone.Warning : Tone.Neutral)
		: null;

	private string Number(long value) => T.FormatNumber((decimal)value, 0);

	private string RangeText => _page is { Items.Length: > 0 } page ? T.Logs.Range(Number(page.Items[^1].Id), Number(page.Items[0].Id)) : string.Empty;

	private string ScannedText => _page is { } page ? T.Logs.Scanned(Number(page.ScannedFrom), Number(page.ScannedTo), page.Items.Length) : string.Empty;

	/// <summary>С фильтром страница неполная, а старее ещё есть записи: сервер дошёл до края окна проверки.</summary>
	private bool Partial => _filter.IsFiltered && _page is { NextBefore: not null } page && page.Items.Length < _filter.Take;
}
