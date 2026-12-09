using Microsoft.AspNetCore.Components;
using WebWasm.Localization;
using WebWasm.Models;

namespace WebWasm.Components;

/// <summary>
/// Вкладка «Скидка за объём» графика калькулятора: заказы из 1–10 машин каждого тоннажа на том же пути, что у графика,
/// скидка VolumePriceProgression на их доставку и комиссию и итоговая цена у покупателя с компанией и без. Заказ из одной
/// машины ключ не меняет, он для сравнения. Точку оси графика (долю пути по городу) задаёт свой ползунок, она общая с
/// графиком. По умолчанию строки идут по убыванию скидки покупателя с компанией; порядок меняет заголовок колонки.
/// </summary>
public partial class VolumeTable
{
	[Parameter, EditorRequired] public PricingSimulationResult Result { get; set; } = default!;

	/// <summary>Цена за тонну (итог, делённый на вес заказа строки) вместо цены заказа — как флажок над графиком.</summary>
	[Parameter] public bool PerTon { get; set; }

	/// <summary>Тоннажи и типы покупателя, скрытые фильтрами под графиком.</summary>
	[Parameter] public IReadOnlySet<uint> HiddenWeights { get; set; } = new HashSet<uint>();
	[Parameter] public IReadOnlySet<bool> HiddenBuyers { get; set; } = new HashSet<bool>();

	[Parameter] public int SelectedIndex { get; set; }
	[Parameter] public EventCallback<int> SelectedIndexChanged { get; set; }

	private enum SortKind
	{
		Discount,
		Price,
		Order,
	}

	private static readonly bool[] BuyerOrder = [true, false];

	private SortKind _sort = SortKind.Discount;
	private bool _sortCompany = true;

	private bool[] Buyers => [.. BuyerOrder.Where(x => !HiddenBuyers.Contains(x))];

	private int Steps => Result.Series.Select(x => x.Points.Length).DefaultIfEmpty(1).Max();

	private int Index => Math.Clamp(SelectedIndex, 0, Math.Max(0, Steps - 1));

	private PricingSimulationPoint? Point => Result.Series.FirstOrDefault(x => x.Points.Length > Index)?.Points[Index];

	/// <summary>Сортировка по колонкам скрытого покупателя переходит на видимого.</summary>
	private bool SortCompany => Buyers.Contains(_sortCompany) ? _sortCompany : Buyers.FirstOrDefault(true);

	private PricingSimulationVolumeRow[] Rows
	{
		get
		{
			var rows = Result.VolumeRows.Where(x => !HiddenWeights.Contains(x.WeightKg));
			var company = SortCompany;
			return _sort switch
			{
				SortKind.Order => [.. rows.OrderBy(x => x.Tons).ThenBy(x => x.WeightKg)],
				SortKind.Price => [.. rows
					.OrderByDescending(x => HasPrice(PriceOf(x, company)) ? Value(x, PriceOf(x, company)) : decimal.MinValue)
					.ThenBy(x => x.Tons)],
				_ => [.. rows
					.OrderByDescending(x => Math.Abs(PriceOf(x, company).VolumeMultiplier - 1m))
					.ThenBy(x => x.WeightKg)
					.ThenBy(x => x.Deliveries)],
			};
		}
	}

	private static PricingSimulationVolumePrice PriceOf(PricingSimulationVolumeRow row, bool company) => company ? row.Company : row.NoCompany;

	private bool HasPrice(PricingSimulationVolumePrice price) => price.Error is null && price.Totals.Length > Index;

	private decimal Value(PricingSimulationVolumeRow row, PricingSimulationVolumePrice price) =>
		PerTon && row.Tons > 0 ? price.Totals[Index] / (decimal)row.Tons : price.Totals[Index];

	/// <summary>Во сколько VolumePriceProgression меняет доставку и комиссию: множитель − 1. У одной машины ключ не действует.</summary>
	private string Effect(PricingSimulationVolumeRow row, PricingSimulationVolumePrice price) =>
		row.Deliveries > 1 ? T.Pricing.SignedShare(price.VolumeMultiplier - 1m) : Texts.Dash;

	private string? SortState(SortKind kind, bool company) =>
		_sort != kind || (kind != SortKind.Order && SortCompany != company) ? null
		: kind == SortKind.Order ? "ascending" : "descending";

	private void SortBy(SortKind kind, bool company)
	{
		_sort = kind;
		_sortCompany = company;
	}

	private async Task OnShareInput(ChangeEventArgs e)
	{
		if (int.TryParse(e.Value?.ToString(), out var index))
		{
			await SelectedIndexChanged.InvokeAsync(index);
		}
	}
}
