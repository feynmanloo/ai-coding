
#nullable enable

namespace WorkBuddy.Admin
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetEnterpriseInfoResponseData
    {
        /// <summary>
        /// Example: ehs0z1example
        /// </summary>
        /// <example>ehs0z1example</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseId")]
        public string? EnterpriseId { get; set; }

        /// <summary>
        /// Example: test
        /// </summary>
        /// <example>test</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseName")]
        public string? EnterpriseName { get; set; }

        /// <summary>
        /// Example: https://myqcloud.com/enterprise_logo/ehs0z1example/default.png
        /// </summary>
        /// <example>https://myqcloud.com/enterprise_logo/ehs0z1example/default.png</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseLogo")]
        public string? EnterpriseLogo { get; set; }

        /// <summary>
        /// Example: e35189f2-6f43-479b-94ec-0c03a0258a21
        /// </summary>
        /// <example>e35189f2-6f43-479b-94ec-0c03a0258a21</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseCreatorId")]
        public string? EnterpriseCreatorId { get; set; }

        /// <summary>
        /// Example: 15295279527
        /// </summary>
        /// <example>15295279527</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseCreatorName")]
        public string? EnterpriseCreatorName { get; set; }

        /// <summary>
        /// Example: ultimate
        /// </summary>
        /// <example>ultimate</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseType")]
        public string? EnterpriseType { get; set; }

        /// <summary>
        /// Example: 2025-04-03
        /// </summary>
        /// <example>2025-04-03</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterpriseCreatedAt")]
        public string? EnterpriseCreatedAt { get; set; }

        /// <summary>
        /// Example: unified
        /// </summary>
        /// <example>unified</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("accountType")]
        public string? AccountType { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sso")]
        public global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataSso? Sso { get; set; }

        /// <summary>
        /// 专享版企业信息
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("exclusiveInfo")]
        public global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataExclusiveInfo? ExclusiveInfo { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseData" /> class.
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: ehs0z1example
        /// </param>
        /// <param name="enterpriseName">
        /// Example: test
        /// </param>
        /// <param name="enterpriseLogo">
        /// Example: https://myqcloud.com/enterprise_logo/ehs0z1example/default.png
        /// </param>
        /// <param name="enterpriseCreatorId">
        /// Example: e35189f2-6f43-479b-94ec-0c03a0258a21
        /// </param>
        /// <param name="enterpriseCreatorName">
        /// Example: 15295279527
        /// </param>
        /// <param name="enterpriseType">
        /// Example: ultimate
        /// </param>
        /// <param name="enterpriseCreatedAt">
        /// Example: 2025-04-03
        /// </param>
        /// <param name="accountType">
        /// Example: unified
        /// </param>
        /// <param name="sso"></param>
        /// <param name="exclusiveInfo">
        /// 专享版企业信息
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetEnterpriseInfoResponseData(
            string? enterpriseId,
            string? enterpriseName,
            string? enterpriseLogo,
            string? enterpriseCreatorId,
            string? enterpriseCreatorName,
            string? enterpriseType,
            string? enterpriseCreatedAt,
            string? accountType,
            global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataSso? sso,
            global::WorkBuddy.Admin.GetEnterpriseInfoResponseDataExclusiveInfo? exclusiveInfo)
        {
            this.EnterpriseId = enterpriseId;
            this.EnterpriseName = enterpriseName;
            this.EnterpriseLogo = enterpriseLogo;
            this.EnterpriseCreatorId = enterpriseCreatorId;
            this.EnterpriseCreatorName = enterpriseCreatorName;
            this.EnterpriseType = enterpriseType;
            this.EnterpriseCreatedAt = enterpriseCreatedAt;
            this.AccountType = accountType;
            this.Sso = sso;
            this.ExclusiveInfo = exclusiveInfo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetEnterpriseInfoResponseData" /> class.
        /// </summary>
        public GetEnterpriseInfoResponseData()
        {
        }

    }
}