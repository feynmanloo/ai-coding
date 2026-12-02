
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RevokeLicenseMembersResponseDataFailedListItem
    {
        /// <summary>
        /// WorkBuddy 用户 UUID；alias 未命中时省略<br/>
        /// Example: 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d
        /// </summary>
        /// <example>7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("userId")]
        public string? UserId { get; set; }

        /// <summary>
        /// 入参为 oneidAliasIds 时回填
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("oneidAliasId")]
        public string? OneidAliasId { get; set; }

        /// <summary>
        /// Example: LICENSE_NOT_GRANTED
        /// </summary>
        /// <example>LICENSE_NOT_GRANTED</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::WorkBuddy.Admin.JsonConverters.RevokeLicenseMembersResponseDataFailedListItemCodeJsonConverter))]
        public global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode? Code { get; set; }

        /// <summary>
        /// Example: user has no active license
        /// </summary>
        /// <example>user has no active license</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseDataFailedListItem" /> class.
        /// </summary>
        /// <param name="userId">
        /// WorkBuddy 用户 UUID；alias 未命中时省略<br/>
        /// Example: 7b2e0d1a-8b4c-3d09-8e6a-0d0e1c2b3a4d
        /// </param>
        /// <param name="oneidAliasId">
        /// 入参为 oneidAliasIds 时回填
        /// </param>
        /// <param name="code">
        /// Example: LICENSE_NOT_GRANTED
        /// </param>
        /// <param name="reason">
        /// Example: user has no active license
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RevokeLicenseMembersResponseDataFailedListItem(
            string? userId,
            string? oneidAliasId,
            global::WorkBuddy.Admin.RevokeLicenseMembersResponseDataFailedListItemCode? code,
            string? reason)
        {
            this.UserId = userId;
            this.OneidAliasId = oneidAliasId;
            this.Code = code;
            this.Reason = reason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RevokeLicenseMembersResponseDataFailedListItem" /> class.
        /// </summary>
        public RevokeLicenseMembersResponseDataFailedListItem()
        {
        }

    }
}