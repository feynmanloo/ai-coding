
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 上传并发布到集合时 `metadata` part 的 JSON 结构；无参数时传 {}。拒绝未知字段，最多 64 KiB。<br/>
    /// Example: {}
    /// </summary>
    public sealed partial class CreateExtensionInCollectionMetadata
    {
        /// <summary>
        /// 仅 Skill 可指定版本；省略由服务生成。Plugin 版本来自包 manifest，不可覆盖。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; set; }

        /// <summary>
        /// 企业分类ID，省略时不指定分类。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("categoryId")]
        public string? CategoryId { get; set; }

        /// <summary>
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("distribution")]
        public global::Qoder.Admin.MarketDistribution? Distribution { get; set; }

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
        /// Initializes a new instance of the <see cref="CreateExtensionInCollectionMetadata" /> class.
        /// </summary>
        /// <param name="version">
        /// 仅 Skill 可指定版本；省略由服务生成。Plugin 版本来自包 manifest，不可覆盖。
        /// </param>
        /// <param name="categoryId">
        /// 企业分类ID，省略时不指定分类。
        /// </param>
        /// <param name="distribution">
        /// 内容的下发范围和客户端启用策略。新上传或注册时省略则默认 scope=none、clientPolicy=configurable。
        /// </param>
        /// <param name="changeNote">
        /// 变更说明，最多 1024 个 UTF-8 字节。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateExtensionInCollectionMetadata(
            string? version,
            string? categoryId,
            global::Qoder.Admin.MarketDistribution? distribution,
            string? changeNote)
        {
            this.Version = version;
            this.CategoryId = categoryId;
            this.Distribution = distribution;
            this.ChangeNote = changeNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateExtensionInCollectionMetadata" /> class.
        /// </summary>
        public CreateExtensionInCollectionMetadata()
        {
        }

    }
}