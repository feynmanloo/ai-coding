#nullable enable

namespace Trae.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class QuotaTraeModelQuotaTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Trae.Admin.QuotaTraeModelQuotaType?>
    {
        /// <inheritdoc />
        public override global::Trae.Admin.QuotaTraeModelQuotaType? Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case global::System.Text.Json.JsonTokenType.String:
                {
                    var stringValue = reader.GetString();
                    if (stringValue != null)
                    {
                        return global::Trae.Admin.QuotaTraeModelQuotaTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Trae.Admin.QuotaTraeModelQuotaType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Trae.Admin.QuotaTraeModelQuotaType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Trae.Admin.QuotaTraeModelQuotaType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Trae.Admin.QuotaTraeModelQuotaTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
