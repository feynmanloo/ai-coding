#nullable enable

namespace Qoder.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class ListExtensionCollectionsProductNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Qoder.Admin.ListExtensionCollectionsProduct?>
    {
        /// <inheritdoc />
        public override global::Qoder.Admin.ListExtensionCollectionsProduct? Read(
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
                        return global::Qoder.Admin.ListExtensionCollectionsProductExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Qoder.Admin.ListExtensionCollectionsProduct)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Qoder.Admin.ListExtensionCollectionsProduct?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Qoder.Admin.ListExtensionCollectionsProduct? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Qoder.Admin.ListExtensionCollectionsProductExtensions.ToValueString(value.Value));
            }
        }
    }
}
