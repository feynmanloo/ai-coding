#nullable enable

namespace Qoder.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListOfficialModelsScenarioTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Qoder.Admin.ListOfficialModelsScenarioType?>
    {
        /// <inheritdoc />
        public override global::Qoder.Admin.ListOfficialModelsScenarioType? Read(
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
                        return global::Qoder.Admin.ListOfficialModelsScenarioTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Qoder.Admin.ListOfficialModelsScenarioType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Qoder.Admin.ListOfficialModelsScenarioType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Qoder.Admin.ListOfficialModelsScenarioType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Qoder.Admin.ListOfficialModelsScenarioTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
