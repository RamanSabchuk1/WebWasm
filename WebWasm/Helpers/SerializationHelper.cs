using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using WebWasm.Components;
using WebWasm.Models;

namespace WebWasm.Helpers;

public static class SerializationHelper
{
	public static JsonSerializerOptions SerializerOptions() => new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true,
		WriteIndented = false,
		TypeInfoResolver = AppJsonSerializerContext.Default
	};

	/// <summary>
	/// Source-generated metadata of <typeparamref name="T"/> (trim-safe JSON). Throws NotSupportedException
	/// if the type is missing in <see cref="AppJsonSerializerContext"/>.
	/// </summary>
	public static JsonTypeInfo<T> TypeInfo<T>(this JsonSerializerOptions options) =>
		(JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));
}

[JsonSourceGenerationOptions(
	PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
	WriteIndented = false,
	UseStringEnumConverter = true)]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(DateOnly))]
[JsonSerializable(typeof(DateTime))]
[JsonSerializable(typeof(Company))]
[JsonSerializable(typeof(Company[]))]
[JsonSerializable(typeof(DeviceToken))]
[JsonSerializable(typeof(DeviceToken[]))]
[JsonSerializable(typeof(ActivityRecord))]
[JsonSerializable(typeof(ActivityRecord[]))]
[JsonSerializable(typeof(Log))]
[JsonSerializable(typeof(Log[]))]
[JsonSerializable(typeof(MaterialType))]
[JsonSerializable(typeof(MaterialType[]))]
[JsonSerializable(typeof(User))]
[JsonSerializable(typeof(User[]))]
[JsonSerializable(typeof(UserInfo))]
[JsonSerializable(typeof(Order))]
[JsonSerializable(typeof(Order[]))]
[JsonSerializable(typeof(CreditCardInfo))]
[JsonSerializable(typeof(CreditCardInfo[]))]
[JsonSerializable(typeof(Producer))]
[JsonSerializable(typeof(Producer[]))]
[JsonSerializable(typeof(Region))]
[JsonSerializable(typeof(Region[]))]
[JsonSerializable(typeof(Suggestion))]
[JsonSerializable(typeof(Suggestion[]))]
[JsonSerializable(typeof(Vehicle))]
[JsonSerializable(typeof(Vehicle[]))]
[JsonSerializable(typeof(Driver))]
[JsonSerializable(typeof(Driver[]))]
[JsonSerializable(typeof(DriverSlot))]
[JsonSerializable(typeof(DriverSlot[]))]
[JsonSerializable(typeof(MaterialTypeInfo))]
[JsonSerializable(typeof(CalculationInfoRequest))]
[JsonSerializable(typeof(CalculationInfo))]
[JsonSerializable(typeof(CalculationInfo[]))]
[JsonSerializable(typeof(MutateLevel))]
[JsonSerializable(typeof(UpdateLevelGeometry))]
[JsonSerializable(typeof(UpdateLevelPriceInfo))]
[JsonSerializable(typeof(UsersFilterState))]
[JsonSerializable(typeof(OrdersFilterState))]
[JsonSerializable(typeof(TurnoverFilterState))]
[JsonSerializable(typeof(TurnoverInfo))]
[JsonSerializable(typeof(PhotoDto))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(Level))]
[JsonSerializable(typeof(CreateUser))]
[JsonSerializable(typeof(CreateCompany))]
[JsonSerializable(typeof(CreateProducer))]
[JsonSerializable(typeof(CreateVehicle))]
[JsonSerializable(typeof(CreateRegion))]
[JsonSerializable(typeof(CreateDriver))]
[JsonSerializable(typeof(CreateDriverSlot))]
[JsonSerializable(typeof(List<CreateDriverSlot>))]
[JsonSerializable(typeof(MutateLoadingPlace))]
[JsonSerializable(typeof(UpdateProducer))]
[JsonSerializable(typeof(UpdateRegion))]
[JsonSerializable(typeof(SetUserNames))]
[JsonSerializable(typeof(Location))]
[JsonSerializable(typeof(BankAccount))]
[JsonSerializable(typeof(PriceInfo))]
[JsonSerializable(typeof(Triangle))]
[JsonSerializable(typeof(LoadingPlace))]
[JsonSerializable(typeof(Delivery))]
[JsonSerializable(typeof(Transaction))]
[JsonSerializable(typeof(CompanyInfo))]
[JsonSerializable(typeof(UpdateCompany))]
[JsonSerializable(typeof(LevelInfo))]
[JsonSerializable(typeof(DeliveryInfo))]
[JsonSerializable(typeof(DeviceTokenInfo))]
[JsonSerializable(typeof(ProducerWorkingTime))]
[JsonSerializable(typeof(Login.LoginModel))]
[JsonSerializable(typeof(Login.TokenResponse))]
[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSerializable(typeof(Dictionary<uint, PriceInfo>))]
[JsonSerializable(typeof(DataSecurityLevel))]
[JsonSerializable(typeof(SecurityLevelRequest))]
[JsonSerializable(typeof(EncryptionPurpose))]
[JsonSerializable(typeof(EncryptionKeyInfo))]
[JsonSerializable(typeof(EncryptionKeyInfo[]))]
[JsonSerializable(typeof(BackfillResult))]
[JsonSerializable(typeof(SetPassportRequest))]
[JsonSerializable(typeof(SortState))]
[JsonSerializable(typeof(CompanyType))]
// Pricing overhaul S5.0/S5.1: тоннажи и настройки ценообразования
[JsonSerializable(typeof(VehicleCapacity))]
[JsonSerializable(typeof(VehicleCapacity[]))]
[JsonSerializable(typeof(VehicleCapacityOption))]
[JsonSerializable(typeof(VehicleCapacityOption[]))]
[JsonSerializable(typeof(CreateVehicleCapacityRequest))]
[JsonSerializable(typeof(UpdateVehicleCapacityRequest))]
[JsonSerializable(typeof(PricingSettingItem))]
[JsonSerializable(typeof(PricingSettingItem[]))]
[JsonSerializable(typeof(SetPricingSettingRequest))]
[JsonSerializable(typeof(PricingSimulationInput))]
[JsonSerializable(typeof(PricingSimulationResult))]
[JsonSerializable(typeof(PricingSimulationOptions))]
[JsonSerializable(typeof(SetOrderCalculationRequest))]
[JsonSerializable(typeof(SetPreferredDeliveryTimeRequest))]
[JsonSerializable(typeof(SetOrderCommentRequest))]
internal partial class AppJsonSerializerContext : JsonSerializerContext;
