
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// 仅 stdio 可选，环境变量（值为字符串），不得包含凭据；远程协议不得配置。
    /// </summary>
    public sealed partial class MarketConnectorServerEnv
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}