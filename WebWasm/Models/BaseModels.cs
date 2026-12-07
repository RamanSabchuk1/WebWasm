namespace WebWasm.Models;

public record Suggestion(Guid Id, Guid UserInfoId, string Name, Dictionary<string, string> Data, DateTime Created, DateTime? Applied);
public record DeviceToken(Guid Id, Guid UserInfoId, string Token, string Device, Dictionary<string, string>? AdditionalData);
public record DeviceTokenInfo(string DeviceToken, string Name, Dictionary<string, string>? AdditionalData);
public record BankAccount(string BankNumber, string BIC);
public record Location(double Longitude, double Latitude);
public record DriverSlot(Guid Id, Guid DriverId, TimeOnly StartTime, TimeOnly EndTime, DateOnly WorkingDay);
// D-po-25: хвост — разбивка D-po-21 (backend CalculationInfoDto); null = заказ создан до разбивки.
public record CalculationInfo(Guid Id, decimal MaterialCost, DeliveryInfo[] DeliveryInfo, decimal[] CommissionPercentages, decimal Commission, decimal TotalCost,
	decimal? MaterialNetto = null, decimal? MaterialVatAmount = null, decimal? MaterialFeeAmount = null,
	decimal? CommissionVatAmount = null, decimal? CommissionFeeAmount = null);
// Вся детализация доставки — здесь. Fee доставки начисляется на каждую доставку целиком.
public record DeliveryInfo(Guid DeliveryId, double DeliveryRebate, decimal Cost, decimal TotalPrice, uint Weight, decimal Vat, decimal VatAmount = 0m, decimal FeeAmount = 0m);
public record CreditCardInfo(Guid Id, Guid UserInfoId, string MaskedCard, DateTime ExpirationDate, DateTime UnbindAt);
// Форма совпадает с backend UserDto (Kliffort.Application/Users/Models/UserDto.cs): без User-level IsActive
// (активность пользователя живёт на UserInfo.IsActive). SecurityClearanceLevel — позиционный (как в backend DTO),
// дефолт Public не мешает STJ-десериализации (отсутствует в JSON → Public).
public record User(Guid Id, string Login, bool UserVerified, UserInfo UserInfo, ICollection<RoleType> Roles, DataSecurityLevel SecurityClearanceLevel = DataSecurityLevel.Public);
// Vat — НДС компании долей (0.2 = 20 %), null — освобождена от НДС законом. Поле обязано быть в JSON (backend отвечает 400 без него).
public record UpdateCompany(Location Location, string Photo, string Name, string Address, string CorporateEmail, double Rebate, string Note, decimal? Vat);
// Форма совпадает с backend CompanyDto (Kliffort.Application/Shared/Models/CompanyDto.cs): IsActive + позиционный SecurityClearanceLevel.
// CompanyType/Created — init-члены (как UserInfo.Passport): не ломают позиционный конструктор/STJ (нет в JSON → дефолт).
public record Company(Guid Id, string Name, double Rebate, bool IsActive, Guid RegionId, Location Location, CompanyInfo? CompanyInfo, ICollection<Vehicle> Vehicles, ICollection<Producer> Producers, DataSecurityLevel SecurityClearanceLevel = DataSecurityLevel.Public)
{
	// Backend: CompanyMapper.GetCompanyType() — Cargo если есть Vehicles, Provider если есть Producers; флаги комбинируются.
	public CompanyType CompanyType { get; init; }
	// У компаний до миграции 20260825200959_AddCreatedToCompany = DateTime.MinValue (0001-01-01) — НЕ отображать.
	public DateTime Created { get; init; }
	// НДС компании; null — не задан (компания создана до обязательного НДС), форма просит его выбрать.
	public CompanyVat? Vat { get; init; }
}
// Rate — доля (0.2 = 20 %), null — освобождена от НДС законом (в расчёте как 0, но это не «0 %»).
public record CompanyVat(decimal? Rate);
// Note — свободный текст (сейчас ФИО директора), null у компаний, созданных до появления поля.
public record CompanyInfo(Guid Id, string Address, string CorporateEmail, string UNP, BankAccount BankAccount, string LegalType, string Photo, string? Note);
public record Delivery(Guid Id, uint NetoWeight, uint GrossWeight, uint AppliedWeight, string State, BatchInfo? BatchInfo, decimal DeliveryCost, Driver? Driver);
// ТТН доставки: серия бланка (до 2 латинских букв), номер и дата накладной.
public record BatchInfo(int Number, string Serial, DateTime Date);
public record Driver(Guid Id, string Photo, ICollection<Vehicle>? Vehicles, UserInfo? UserInfo);
public record Level(Guid Id, byte CalculationAlgorithm, LevelType Type, ICollection<Triangle> Triangles, LevelInfo? Info);
public record LevelInfo(Guid Id, Guid LevelId, Dictionary<uint, PriceInfo> Info);
public record LoadingPlace(Guid Id, string Name, Location Location, decimal Cost, int Volume, MaterialType? MaterialType, Producer? Producer);
public record MaterialType(Guid Id, Guid? ParentId, string Name, string Description, double Solidity, string Photo);
public record Order(Guid Id, string Name, string Address, Guid RegionLevelId, double TotalWeight, double TotalKm, decimal Cost, DateTime PreferredDeliveryTime, TimeSpan Duration, Location Location, LoadingPlace? LoadingPlace, string State, string Comment, OrderStatus Status, UserInfo? UserInfo, DateTime Created, ICollection<Delivery> Deliveries, ICollection<Transaction> Transactions);
public record Transaction(Guid Id, decimal Amount, DateTime Date, PaymentMethodType PaymentMethod, PaymentTransactionType Status);
public record Producer(Guid Id, Company? Company, string Name, ICollection<ProducerWorkingTime> ProducerWorkingTime, ICollection<LoadingPlace> LoadingPlaces);
public record Region(Guid Id, string Name, string TimeZone, ICollection<Level> Levels);
public record Triangle(Location Point1, Location Point2, Location Point3);
public record UserInfo(Guid Id, string FirstName, string MiddleName, string LastName, string MobilePhone, bool IsActive, Company? Company)
{
	// Backend-контракт: UserInfoDto.Passport (Kliffort.Application/Shared/Models/UserInfoDto.cs) —
	// IReadOnlyDictionary<string,string>? с ключами passport.number / passport.identificationNumber /
	// passport.issuedBy / passport.issuedDate. Присутствует только при effectiveLevel >= Sensitive(4),
	// иначе null (secure projection, D7). init-член — не ломает позиционный конструктор/STJ (нет в JSON → null).
	public Dictionary<string, string>? Passport { get; init; }
	public Company? Company { get; set; } = Company;
}
public record Vehicle(Guid Id, Guid DriverId, Guid CompanyId, string Model, string RegistrationNumber, uint VehicleWeight, uint LoadCapacity, string Photo, Driver? Driver) { public Driver? Driver { get; set; } = Driver; }
public record ActivityRecord(string Description, DateTime Date);
// GET /counts/turnover?from&to — оборот (Σ TotalCost) и прибыль до налогов (Σ Commission) за период.
public record TurnoverInfo(decimal Turnover, decimal Profit);
/// <summary>Свойство события журнала сервера (StatusCode, RequestPath, SourceContext…). У составного значения — XML Serilog.</summary>
public record LogProperty(string Key, string Value);

/// <summary>Запись журнала сервера. TimeStamp — UTC без пометки зоны.</summary>
public record LogEntry(long Id, string Level, string Message, string MessageTemplate, DateTime TimeStamp, string? Exception, LogProperty[] Properties);

/// <summary>
/// Страница журнала, новые первыми. NextBefore — граница для более старых записей (null — старее нет). С фильтрами
/// сервер проверяет не больше ScanWindow записей за запрос: ScannedFrom…ScannedTo — какие Id проверены.
/// </summary>
public record LogPage(LogEntry[] Items, long? NextBefore, long ScannedFrom, long ScannedTo, int ScanWindow);
public record struct ProducerWorkingTime(TimeOnly StartLoadingHours, TimeOnly EndLoadingHours, TimeOnly StartWorkingHours, TimeOnly EndWorkingHours, DayOfWeek DayOfWeek);
public record struct PriceInfo(decimal MinPrice, decimal MaxPrice);

public record MutateLoadingPlace(string Name, Location Location, Guid MaterialTypeId, decimal Cost, int Volume);
public record CalculationInfoRequest(ICollection<Guid> OrderIds);
public record MaterialTypeInfo(Guid? ParentId, string Name, string Description, double Solidity, string Photo);
public record UpdateProducer(ICollection<ProducerWorkingTime> ProducerWorkingTime);
public record UpdateRegion(string Name, string TimeZone);
public record CreateCompany(Location Location, BankAccount BankAccount, string Photo, string Name, string Address, string CorporateEmail, string UNP, string LegalType, double Rebate, string Note, decimal? Vat);
public record CompanyUpdate(Guid CompanyId, UpdateCompany Data);

/// <summary>Result of the company form: a new company or changes to an existing one (C# 15 union, closed set).</summary>
public union CompanySubmit(CreateCompany, CompanyUpdate);
public record CreateDriver(string Photo, string FirstName, string MiddleName, string LastName, string MobilePhone, Guid? CompanyId);
public record CreateDriverSlot(TimeOnly StartTime, TimeOnly EndTime, DateOnly WorkingDay);
public record CreateProducer(ICollection<ProducerWorkingTime> ProducerWorkingTime, string Name);
public record MutateLevel(LevelType Type, byte CalculationAlgorithm, ICollection<Location> Points, Dictionary<uint, PriceInfo> Info);
public record UpdateLevelGeometry(ICollection<Location> Points);
public record UpdateLevelPriceInfo(Dictionary<uint, PriceInfo> Info, byte CalculationAlgorithm, LevelType Type);
public record CreateUser(Guid CompanyId, string FirstName, string MiddleName, string LastName, string MobilePhone, RoleType[] Roles);
public record CreateVehicle(string Model, string RegistrationNumber, uint VehicleWeight, uint LoadCapacity, string Photo, Guid DriverId);
public record CreateRegion(string Name, string TimeZone);
public record SetUserNames(string FirstName, string? MiddleName, string LastName)
{
	public string FirstName { get; set; } = FirstName;
	public string? MiddleName { get; set; } = MiddleName;
	public string LastName { get; set; } = LastName;
}

public enum LevelType
{
	Neighborhood,
	City
}

public enum RoleType
{
	Driver,
	TransportManager,
	OperatorProducer,
	AccountAdmin,
	SuperAdmin
}
// enum DataSecurityLevel вынесен в Models/SecurityModels.cs (канон, синхронизирован с backend по D43).

// Синхронизирован с backend Kliffort.Contracts/Models/Companies/CompanyType.cs (D43).
[Flags]
public enum CompanyType
{
	None = 0,
	Buyer = 1,
	Cargo = 2,
	Provider = 4,
}


public enum OrderStatus
{
	Draft,
	WaitingApprove,
	PaymentPending,
	Active,
	Completed,
	CorruptedPayment,
	Cancelled,
	Archived,
	Deleted,
	PaymentInProgress,
	Weighted
}

public enum PaymentMethodType
{
	None,
	Card,
	BindCard,
	TokenizedCard,
}

public enum PaymentTransactionType
{
	None = 0,
	Completed = 1,
	Declined = 2,
	Authorized = 4,
	PartialRefunded = 5,
	Voided = 7,
	Failed = 8,
	PartialVoided = 9,
	Recurrent = 10,
	Refunded = 11,
	Blocked = 12,
	Verification = 23,
	Pending = 24,
	Cancelled = 25
}
public record PhotoDto(string Photo);
