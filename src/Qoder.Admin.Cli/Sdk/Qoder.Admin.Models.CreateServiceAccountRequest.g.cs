
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateServiceAccountRequest
    {
        /// <summary>
        /// 去除首尾空白后长度为 1 至 100；同一组织内唯一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 去除首尾空白后最长 500 个字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// `-1` 或有限的非负数；默认 `-1`。`-1` 不设置独立上限，`0` 冻结，大于 `0` 为当前账期 Credits 上限。<br/>
        /// Default Value: -1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        public double? LimitAmount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 去除首尾空白后长度为 1 至 100；同一组织内唯一。
        /// </param>
        /// <param name="description">
        /// 去除首尾空白后最长 500 个字符。
        /// </param>
        /// <param name="limitAmount">
        /// `-1` 或有限的非负数；默认 `-1`。`-1` 不设置独立上限，`0` 冻结，大于 `0` 为当前账期 Credits 上限。<br/>
        /// Default Value: -1
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateServiceAccountRequest(
            string name,
            string? description,
            double? limitAmount)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.LimitAmount = limitAmount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateServiceAccountRequest" /> class.
        /// </summary>
        public CreateServiceAccountRequest()
        {
        }

    }
}