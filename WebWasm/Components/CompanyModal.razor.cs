using Microsoft.AspNetCore.Components;
using WebWasm.Models;

namespace WebWasm.Components;

public partial class CompanyModal
{
	[Parameter] public Company? EditingCompany { get; set; }
	[Parameter] public bool IsOpen { get; set; }
	[Parameter] public EventCallback OnClose { get; set; }
	[Parameter] public EventCallback<CompanySubmit> OnSubmit { get; set; }
	private bool IsEditMode => EditingCompany is not null;

	private string _name = string.Empty;
	private string _address = string.Empty;
	private string _corporateEmail = string.Empty;
	private string _unp = string.Empty;
	private string _legalType = string.Empty;
	private string _bankNumber = string.Empty;
	private string _bic = string.Empty;
	private string _photo = string.Empty;
	private string _note = string.Empty;
	private double _rebate;
	// НДС в процентах для формы; на backend уходит долей. null и не «освобождена» — ещё не выбран.
	private decimal? _vatPercent;
	private bool _vatExempt;
	private Location? _location;
	private bool _showErrors;

	private bool _wasOpen;

	protected override void OnParametersSet()
	{
		// Форма заполняется только при открытии: перерисовка родителя (например после ошибки сохранения) не стирает ввод.
		if (IsOpen && !_wasOpen)
		{
			ResetForm();
			if (EditingCompany is not null)
			{
				var info = EditingCompany.CompanyInfo;
				_name = EditingCompany.Name;
				_address = info?.Address ?? string.Empty;
				_corporateEmail = info?.CorporateEmail ?? string.Empty;
				_unp = info?.UNP ?? string.Empty;
				_legalType = info?.LegalType ?? string.Empty;
				_bankNumber = info?.BankAccount.BankNumber ?? string.Empty;
				_bic = info?.BankAccount.BIC ?? string.Empty;
				_photo = info?.Photo ?? string.Empty;
				_note = info?.Note ?? string.Empty;
				_rebate = EditingCompany.Rebate;
				_vatExempt = EditingCompany.Vat is { Rate: null };
				_vatPercent = EditingCompany.Vat?.Rate * 100m;
				_location = EditingCompany.Location;
			}
		}

		_wasOpen = IsOpen;
	}

	private void ResetForm()
	{
		_name = string.Empty;
		_address = string.Empty;
		_corporateEmail = string.Empty;
		_unp = string.Empty;
		_legalType = string.Empty;
		_bankNumber = string.Empty;
		_bic = string.Empty;
		_photo = string.Empty;
		_note = string.Empty;
		_rebate = 0;
		_vatPercent = null;
		_vatExempt = false;
		_location = null;
		_showErrors = false;
	}

	private void HandleLocationChanged(Location location)
	{
		_location = location;
	}

	private bool IsValid =>
		!string.IsNullOrWhiteSpace(_name) &&
		!string.IsNullOrWhiteSpace(_address) &&
		!string.IsNullOrWhiteSpace(_corporateEmail) &&
		!string.IsNullOrWhiteSpace(_unp) &&
		!string.IsNullOrWhiteSpace(_legalType) &&
		!string.IsNullOrWhiteSpace(_bankNumber) &&
		!string.IsNullOrWhiteSpace(_bic) &&
		!string.IsNullOrWhiteSpace(_note) &&
		(_vatExempt || _vatPercent is >= 0 and <= 100) &&
		_location is not null;

	private decimal? Vat => _vatExempt ? null : _vatPercent / 100m;

	private async Task HandleSubmit()
	{
		if (!IsValid || _location is null)
		{
			_showErrors = true;
			return;
		}

		CompanySubmit submit = EditingCompany is { } editing
			? new CompanyUpdate(editing.Id, new UpdateCompany(_location, _photo, _name, _address, _corporateEmail, _rebate, _note, Vat))
			: new CreateCompany(_location, new BankAccount(_bankNumber, _bic), _photo, _name, _address, _corporateEmail, _unp, _legalType, _rebate, _note, Vat);

		await OnSubmit.InvokeAsync(submit);
	}

	private async Task CloseModal()
	{
		ResetForm();
		await OnClose.InvokeAsync();
	}
}
