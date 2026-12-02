
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateBillingGroupRequest
    {
        /// <summary>
        /// 计费组名称；去除首尾空格后不能为空，有效计费组中唯一；`Unassigned`（不区分大小写）为保留名称。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 计费组描述。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateBillingGroupRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// 计费组名称；去除首尾空格后不能为空，有效计费组中唯一；`Unassigned`（不区分大小写）为保留名称。
        /// </param>
        /// <param name="description">
        /// 计费组描述。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateBillingGroupRequest(
            string name,
            string? description)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateBillingGroupRequest" /> class.
        /// </summary>
        public CreateBillingGroupRequest()
        {
        }

    }
}