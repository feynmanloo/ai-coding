#nullable enable

namespace WorkBuddy.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateUsageDefaultQuotaRequestLimitTypeJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType>
    {
        /// <inheritdoc />
        public override global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType Read(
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
                        return global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitTypeExtensions.ToEnum(stringValue) ?? default;
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitType value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            writer.WriteStringValue(global::WorkBuddy.Admin.UpdateUsageDefaultQuotaRequestLimitTypeExtensions.ToValueString(value));
        }
    }
}
