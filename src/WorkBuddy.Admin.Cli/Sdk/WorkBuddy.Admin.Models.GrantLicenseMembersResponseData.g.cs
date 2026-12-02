
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    /// 批量授权响应
    /// </summary>
    public sealed partial class GrantLicenseMembersResponseData
    {
        /// <summary>
        /// 本次实际授权成功的用户数<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("grantedCount")]
        public int? GrantedCount { get; set; }

        /// <summary>
        /// 原本就已拥有授权的用户 UUID 列表（未重复授权）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alreadyGrantedUserIds")]
        public global::System.Collections.Generic.IList<string>? AlreadyGrantedUserIds { get; set; }

        /// <summary>
        /// 授权失败的用户 UUID 列表（通常为配额不足或下游异常）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("failedUserIds")]
        public global::System.Collections.Generic.IList<string>? FailedUserIds { get; set; }

        /// <summary>
        /// 无效的用户 ID 列表（UUID 格式正确但用户不存在或不属于该企业，已跳过）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserIds")]
        public global::System.Collections.Generic.IList<string>? InvalidUserIds { get; set; }

        /// <summary>
        /// 无效的用户名列表（无法匹配到用户，已跳过）
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidUserNames")]
        public global::System.Collections.Generic.IList<string>? InvalidUserNames { get; set; }

        /// <summary>
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("invalidOneidAliasIds")]
        public global::System.Collections.Generic.IList<string>? InvalidOneidAliasIds { get; set; }

        /// <summary>
        /// 传 oneidAliasIds 时返回：解析出且未被判为无效的 WorkBuddy 用户 UUID，顺序同入参。与 invalidOneidAliasIds 不会出现同一个人
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("userIds")]
        public global::System.Collections.Generic.IList<string>? UserIds { get; set; }

        /// <summary>
        /// 授权后剩余的 License 数量<br/>
        /// Example: 56
        /// </summary>
        /// <example>56</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remainingLicense")]
        public long? RemainingLicense { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantLicenseMembersResponseData" /> class.
        /// </summary>
        /// <param name="grantedCount">
        /// 本次实际授权成功的用户数<br/>
        /// Example: 2
        /// </param>
        /// <param name="alreadyGrantedUserIds">
        /// 原本就已拥有授权的用户 UUID 列表（未重复授权）
        /// </param>
        /// <param name="failedUserIds">
        /// 授权失败的用户 UUID 列表（通常为配额不足或下游异常）
        /// </param>
        /// <param name="invalidUserIds">
        /// 无效的用户 ID 列表（UUID 格式正确但用户不存在或不属于该企业，已跳过）
        /// </param>
        /// <param name="invalidUserNames">
        /// 无效的用户名列表（无法匹配到用户，已跳过）
        /// </param>
        /// <param name="invalidOneidAliasIds">
        /// 无法匹配到本企业成员的 OneID alias ID
        /// </param>
        /// <param name="userIds">
        /// 传 oneidAliasIds 时返回：解析出且未被判为无效的 WorkBuddy 用户 UUID，顺序同入参。与 invalidOneidAliasIds 不会出现同一个人
        /// </param>
        /// <param name="remainingLicense">
        /// 授权后剩余的 License 数量<br/>
        /// Example: 56
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantLicenseMembersResponseData(
            int? grantedCount,
            global::System.Collections.Generic.IList<string>? alreadyGrantedUserIds,
            global::System.Collections.Generic.IList<string>? failedUserIds,
            global::System.Collections.Generic.IList<string>? invalidUserIds,
            global::System.Collections.Generic.IList<string>? invalidUserNames,
            global::System.Collections.Generic.IList<string>? invalidOneidAliasIds,
            global::System.Collections.Generic.IList<string>? userIds,
            long? remainingLicense)
        {
            this.GrantedCount = grantedCount;
            this.AlreadyGrantedUserIds = alreadyGrantedUserIds;
            this.FailedUserIds = failedUserIds;
            this.InvalidUserIds = invalidUserIds;
            this.InvalidUserNames = invalidUserNames;
            this.InvalidOneidAliasIds = invalidOneidAliasIds;
            this.UserIds = userIds;
            this.RemainingLicense = remainingLicense;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantLicenseMembersResponseData" /> class.
        /// </summary>
        public GrantLicenseMembersResponseData()
        {
        }

    }
}