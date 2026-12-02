
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 成员 AI 代码排名。
    /// </summary>
    public sealed partial class GetAiCodeMemberRankingResponse
    {
        /// <summary>
        /// 成员排名列表。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("items")]
        public global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeMemberRankingItem>? Items { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeMemberRankingResponse" /> class.
        /// </summary>
        /// <param name="items">
        /// 成员排名列表。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetAiCodeMemberRankingResponse(
            global::System.Collections.Generic.IList<global::Qoder.Admin.AiCodeMemberRankingItem>? items)
        {
            this.Items = items;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetAiCodeMemberRankingResponse" /> class.
        /// </summary>
        public GetAiCodeMemberRankingResponse()
        {
        }

    }
}