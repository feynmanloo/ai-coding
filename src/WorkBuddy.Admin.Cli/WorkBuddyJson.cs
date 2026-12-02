using System.Text.Json.Serialization.Metadata;
using WorkBuddy.Admin;

namespace WorkBuddy.Admin.Cli.Commands;

/// <summary>
/// Resolves typed JSON metadata from the AutoSDK-generated context. The WorkBuddy context is emitted in
/// chunked form (<c>SourceGenerationContextChunk0/1</c>, whose typed properties are internal), so the public
/// <see cref="SourceGenerationContext.GetTypeInfo"/> lookup is the stable access path for commands.
/// </summary>
internal static class WorkBuddyJson
{
    /// <summary>Non-nullable metadata for request bodies; BodyReader rejects null after deserialization.</summary>
    public static JsonTypeInfo<T> Request<T>() where T : class =>
        (JsonTypeInfo<T>?)SourceGenerationContext.Default.GetTypeInfo(typeof(T))
        ?? throw new InvalidOperationException($"类型 {typeof(T)} 未注册到生成的 JSON 上下文。");

    /// <summary>Nullable-annotated metadata for output payloads (data may be absent on the wire).</summary>
    public static JsonTypeInfo<T?> Data<T>() where T : class =>
        (JsonTypeInfo<T?>?)SourceGenerationContext.Default.GetTypeInfo(typeof(T))
        ?? throw new InvalidOperationException($"类型 {typeof(T)} 未注册到生成的 JSON 上下文。");
}
