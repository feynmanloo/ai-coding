
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListSessionUsageDetailsRequest
    {
        /// <summary>
        /// 待查询用量明细的会话 ID，最多 100 个，系统自动去重。可在控制台 **用量管理** &gt; **用量明细** 中查看。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_ids")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> SessionIds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSessionUsageDetailsRequest" /> class.
        /// </summary>
        /// <param name="sessionIds">
        /// 待查询用量明细的会话 ID，最多 100 个，系统自动去重。可在控制台 **用量管理** &gt; **用量明细** 中查看。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListSessionUsageDetailsRequest(
            global::System.Collections.Generic.IList<string> sessionIds)
        {
            this.SessionIds = sessionIds ?? throw new global::System.ArgumentNullException(nameof(sessionIds));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListSessionUsageDetailsRequest" /> class.
        /// </summary>
        public ListSessionUsageDetailsRequest()
        {
        }

    }
}