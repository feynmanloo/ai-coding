#nullable enable

namespace WorkBuddy.Admin.JsonConverters
{
    /// <inheritdoc />
    public sealed class QueryDashboardCompletionRequestViewTypeNullableJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType?>
    {
        /// <inheritdoc />
        public override global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType? Read(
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
                        return global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewTypeExtensions.ToEnum(stringValue);
                    }

                    break;
                }
                case global::System.Text.Json.JsonTokenType.Number:
                {
                    var numValue = reader.GetInt32();
                    return (global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType)numValue;
                }
                case global::System.Text.Json.JsonTokenType.Null:
                {
                    return default(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType?);
                }
                default:
                    throw new global::System.ArgumentOutOfRangeException(nameof(reader));
            }

            return default;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewType? value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            writer = writer ?? throw new global::System.ArgumentNullException(nameof(writer));

            if (value == null)
            {
                writer.WriteNullValue();
            }
            else
            {
                writer.WriteStringValue(global::WorkBuddy.Admin.QueryDashboardCompletionRequestViewTypeExtensions.ToValueString(value.Value));
            }
        }
    }
}
