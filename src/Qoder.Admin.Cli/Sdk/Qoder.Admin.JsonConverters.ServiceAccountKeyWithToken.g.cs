#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Qoder.Admin.JsonConverters
{
    /// <inheritdoc />
    public class ServiceAccountKeyWithTokenJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Qoder.Admin.ServiceAccountKeyWithToken>
    {
        /// <inheritdoc />
        public override global::Qoder.Admin.ServiceAccountKeyWithToken Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();

            global::Qoder.Admin.ServiceAccountKey? serviceAccountKey = default;
            try
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qoder.Admin.ServiceAccountKey), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qoder.Admin.ServiceAccountKey> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qoder.Admin.ServiceAccountKey).Name}");
                serviceAccountKey = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
            }
            catch (global::System.Text.Json.JsonException)
            {
            }
            catch (global::System.InvalidOperationException)
            {
            }

            global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2? serviceAccountKeyWithTokenVariant2 = default;
            try
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2).Name}");
                serviceAccountKeyWithTokenVariant2 = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
            }
            catch (global::System.Text.Json.JsonException)
            {
            }
            catch (global::System.InvalidOperationException)
            {
            }
            var __value = new global::Qoder.Admin.ServiceAccountKeyWithToken(
                serviceAccountKey,

                serviceAccountKeyWithTokenVariant2
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Qoder.Admin.ServiceAccountKeyWithToken value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            writer.WriteStartObject();
            var __writtenPropertyNames = new global::System.Collections.Generic.HashSet<string>(global::System.StringComparer.Ordinal);
            if (value.IsServiceAccountKey)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qoder.Admin.ServiceAccountKey), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qoder.Admin.ServiceAccountKey?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qoder.Admin.ServiceAccountKey).Name}");
                var __element0 = global::System.Text.Json.JsonSerializer.SerializeToElement(value.ServiceAccountKey!, typeInfo);
                if (__element0.ValueKind != global::System.Text.Json.JsonValueKind.Object)
                {
                    throw new global::System.Text.Json.JsonException("AllOf values must serialize as JSON objects.");
                }

                foreach (var __property in __element0.EnumerateObject())
                {
                    if (__writtenPropertyNames.Add(__property.Name))
                    {
                        __property.WriteTo(writer);
                    }
                }
            }
            if (value.IsServiceAccountKeyWithTokenVariant2)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Qoder.Admin.ServiceAccountKeyWithTokenVariant2).Name}");
                var __element1 = global::System.Text.Json.JsonSerializer.SerializeToElement(value.ServiceAccountKeyWithTokenVariant2!, typeInfo);
                if (__element1.ValueKind != global::System.Text.Json.JsonValueKind.Object)
                {
                    throw new global::System.Text.Json.JsonException("AllOf values must serialize as JSON objects.");
                }

                foreach (var __property in __element1.EnumerateObject())
                {
                    if (__writtenPropertyNames.Add(__property.Name))
                    {
                        __property.WriteTo(writer);
                    }
                }
            }
            writer.WriteEndObject();
        }
    }
}