
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class BatchUpdateMemberAddOnCapResponse
    {
        /// <summary>
        /// 更新结果列表，与请求中 `memberIds` 顺序一致。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("members")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.MemberAddOnCapUpdateResult>? Members { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateMemberAddOnCapResponse" /> class.
        /// </summary>
        /// <param name="members">
        /// 更新结果列表，与请求中 `memberIds` 顺序一致。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BatchUpdateMemberAddOnCapResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.MemberAddOnCapUpdateResult>? members)
        {
            this.Members = members;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BatchUpdateMemberAddOnCapResponse" /> class.
        /// </summary>
        public BatchUpdateMemberAddOnCapResponse()
        {
        }

    }
}