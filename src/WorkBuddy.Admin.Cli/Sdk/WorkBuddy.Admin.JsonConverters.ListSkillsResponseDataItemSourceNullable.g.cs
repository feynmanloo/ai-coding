#nullable enable

namespace WorkBuddy.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListSkillsResponseDataItemSourceNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::WorkBuddy.Admin.ListSkillsResponseDataItemSource?>
    {
        /// <inheritdoc />
        public override global::WorkBuddy.Admin.ListSkillsResponseDataItemSource? Read(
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
                        return global::WorkBuddy.Admin.ListSkillsResponseDataItemSourceExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::WorkBuddy.Admin.ListSkillsResponseDataItemSource)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::WorkBuddy.Admin.ListSkillsResponseDataItemSource?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::WorkBuddy.Admin.ListSkillsResponseDataItemSource? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::WorkBuddy.Admin.ListSkillsResponseDataItemSourceExtensions.ToValueString(value.Value));
            }
        }
    }
}
