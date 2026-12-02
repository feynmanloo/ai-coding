#nullable enable

namespace Qoder.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class UsageResourcePackageStatusNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Qoder.Admin.UsageResourcePackageStatus?>
    {
        /// <inheritdoc />
        public override global::Qoder.Admin.UsageResourcePackageStatus? Read(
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
                        return global::Qoder.Admin.UsageResourcePackageStatusExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::Qoder.Admin.UsageResourcePackageStatus)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::Qoder.Admin.UsageResourcePackageStatus?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Qoder.Admin.UsageResourcePackageStatus? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::Qoder.Admin.UsageResourcePackageStatusExtensions.ToValueString(value.Value));
            }
        }
    }
}
