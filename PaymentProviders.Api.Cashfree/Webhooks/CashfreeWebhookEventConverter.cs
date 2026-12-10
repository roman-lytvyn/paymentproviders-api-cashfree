using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PaymentProviders.Api.Cashfree.Webhooks;

/// <summary>Reads the body of a webhook into a <see cref="CashfreeWebhookEvent"/>.</summary>
internal sealed class CashfreeWebhookEventConverter : JsonConverter
{
	public override bool CanWrite => false;

	public override bool CanConvert(Type objectType) => objectType == typeof(CashfreeWebhookEvent);

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
			return null;

		var json = JObject.Load(reader);
		return new CashfreeWebhookEvent
		{
			Type = json["type"]?.Type == JTokenType.Null ? null : (string?)json["type"],
			EventTime = json["event_time"]?.Type == JTokenType.Null ? null : (string?)json["event_time"],
			Data = json["data"] is JObject data ? data.ToObject<CashfreeWebhookData>(serializer) : null
		};
	}

	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer) =>
		throw new NotSupportedException();
}
