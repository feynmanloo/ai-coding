
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateMemberResponse
    {
        /// <summary>
        /// 组织成员。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("member")]
        public global::Qoder.Admin.Member? Member { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMemberResponse" /> class.
        /// </summary>
        /// <param name="member">
        /// 组织成员。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateMemberResponse(
            global::Qoder.Admin.Member? member)
        {
            this.Member = member;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMemberResponse" /> class.
        /// </summary>
        public CreateMemberResponse()
        {
        }

    }
}