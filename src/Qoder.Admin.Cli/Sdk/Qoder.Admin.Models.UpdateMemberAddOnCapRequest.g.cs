
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateMemberAddOnCapRequest
    {
        /// <summary>
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("addOnCap")]
        public long? AddOnCap { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberAddOnCapRequest" /> class.
        /// </summary>
        /// <param name="addOnCap">
        /// 额度上限（非负整数或 null），`null` 表示不限制，`0` 表示禁用。必须显式传入。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateMemberAddOnCapRequest(
            long? addOnCap)
        {
            this.AddOnCap = addOnCap;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateMemberAddOnCapRequest" /> class.
        /// </summary>
        public UpdateMemberAddOnCapRequest()
        {
        }

    }
}