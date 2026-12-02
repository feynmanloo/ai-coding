#nullable enable

namespace WorkBuddy.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class QueryUsageMemberDetailRequestPrincipalTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType?>
    {
        /// <inheritdoc />
        public override global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType? Read(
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
                        return global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::WorkBuddy.Admin.QueryUsageMemberDetailRequestPrincipalTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
