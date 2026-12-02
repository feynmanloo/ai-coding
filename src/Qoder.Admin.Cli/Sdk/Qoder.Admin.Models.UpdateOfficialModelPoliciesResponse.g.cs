
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateOfficialModelPoliciesResponse
    {
        /// <summary>
        /// 更新后的策略，与请求顺序一致；不包含 `displayName`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policies")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate>? Policies { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficialModelPoliciesResponse" /> class.
        /// </summary>
        /// <param name="policies">
        /// 更新后的策略，与请求顺序一致；不包含 `displayName`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOfficialModelPoliciesResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate>? policies)
        {
            this.Policies = policies;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficialModelPoliciesResponse" /> class.
        /// </summary>
        public UpdateOfficialModelPoliciesResponse()
        {
        }

    }
}