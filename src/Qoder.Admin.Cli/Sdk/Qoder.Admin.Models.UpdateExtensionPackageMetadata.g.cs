
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 更新内容包时 `metadata` part 的 JSON 结构；仅支持 version、changeNote（不能传 categoryId 或 distribution）；无参数时传 {}。<br/>
    /// Example: {}
    /// </summary>
    public sealed partial class UpdateExtensionPackageMetadata
    {
        /// <summary>
        /// 仅 Skill 可指定，必须为严格大于当前版本的语义化版本。省略时主版本加 1，次版本和修订版本归零（例如 1.0.0 变为 2.0.0）。Plugin 版本来自包 manifest，也必须严格大于当前版本，不可用 metadata 覆盖。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("changeNote")]
        public string? ChangeNote { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionPackageMetadata" /> class.
        /// </summary>
        /// <param name="version">
        /// 仅 Skill 可指定，必须为严格大于当前版本的语义化版本。省略时主版本加 1，次版本和修订版本归零（例如 1.0.0 变为 2.0.0）。Plugin 版本来自包 manifest，也必须严格大于当前版本，不可用 metadata 覆盖。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateExtensionPackageMetadata(
            string? version,
            string? changeNote)
        {
            this.Version = version;
            this.ChangeNote = changeNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateExtensionPackageMetadata" /> class.
        /// </summary>
        public UpdateExtensionPackageMetadata()
        {
        }

    }
}