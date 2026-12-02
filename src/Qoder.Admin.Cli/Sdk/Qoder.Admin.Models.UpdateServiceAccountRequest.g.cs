
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 至少包含 `name`、`description`、`limitAmount` 中的一个字段；省略的字段保持原值。
    /// </summary>
    public sealed partial class UpdateServiceAccountRequest
    {
        /// <summary>
        /// 去除首尾空白后不能为空，最长 100 个字符；同一组织内唯一。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// 去除首尾空白后最长 500 个字符；空字符串用于清空描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// `-1` 或有限的非负数。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("limitAmount")]
        public double? LimitAmount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateServiceAccountRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 去除首尾空白后不能为空，最长 100 个字符；同一组织内唯一。
        /// </param>
        /// <param name="description">
        /// 去除首尾空白后最长 500 个字符；空字符串用于清空描述。
        /// </param>
        /// <param name="limitAmount">
        /// `-1` 或有限的非负数。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateServiceAccountRequest(
            string? name,
            string? description,
            double? limitAmount)
        {
            this.Name = name;
            this.Description = description;
            this.LimitAmount = limitAmount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateServiceAccountRequest" /> class.
        /// </summary>
        public UpdateServiceAccountRequest()
        {
        }

    }
}