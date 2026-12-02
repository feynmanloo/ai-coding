
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateOfficialModelPoliciesRequest
    {
        /// <summary>
        /// 待更新的策略列表，1–100 项；同一请求中不得重复更新同一目标。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("policies")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate> Policies { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficialModelPoliciesRequest" /> class.
        /// </summary>
        /// <param name="policies">
        /// 待更新的策略列表，1–100 项；同一请求中不得重复更新同一目标。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateOfficialModelPoliciesRequest(
            global::System.Collections.Generic.IList<global::Qoder.Admin.ModelPolicyUpdate> policies)
        {
            this.Policies = policies ?? throw new global::System.ArgumentNullException(nameof(policies));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateOfficialModelPoliciesRequest" /> class.
        /// </summary>
        public UpdateOfficialModelPoliciesRequest()
        {
        }

    }
}