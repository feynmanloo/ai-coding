#nullable enable

namespace WorkBuddy.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class UpdateConnectorPolicyRequestPolicyTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType?>
    {
        /// <inheritdoc />
        public override global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType? Read(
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
                        return global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::WorkBuddy.Admin.UpdateConnectorPolicyRequestPolicyTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
