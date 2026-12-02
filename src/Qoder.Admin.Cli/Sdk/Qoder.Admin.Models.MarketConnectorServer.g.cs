
#nullable enable

namespace Qoder.Admin
{
    /// <summary>
    /// Connector 的单个连接服务器配置。
    /// </summary>
    public sealed partial class MarketConnectorServer
    {
        /// <summary>
        /// 必填，去除首尾空白后不能为空，不允许控制字符。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// 连接协议。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("protocol")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerProtocolJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Qoder.Admin.MarketConnectorServerProtocol Protocol { get; set; }

        /// <summary>
        /// streamable_http 或 sse 必填，必须为 HTTPS URL，不能含用户信息、查询参数（包括空的 ?）或片段。stdio 不得填写。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// stdio 必填，不能仅包含空白或含换行、空字符；远程协议不得填写。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("command")]
        public string? Command { get; set; }

        /// <summary>
        /// 仅 stdio 可选，命令参数；远程协议不得配置。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("args")]
        public global::System.Collections.Generic.IList<string>? Args { get; set; }

        /// <summary>
        /// 仅 stdio 可选，环境变量（值为字符串），不得包含凭据；远程协议不得配置。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("env")]
        public global::System.Collections.Generic.Dictionary<string, string>? Env { get; set; }

        /// <summary>
        /// 可选，默认 true。<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        public bool? Enabled { get; set; }

        /// <summary>
        /// 可选，仅支持 client_direct，默认 client_direct。<br/>
        /// Default Value: client_direct
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("runtimeKind")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Qoder.Admin.JsonConverters.MarketConnectorServerRuntimeKindJsonConverter))]
        public global::Qoder.Admin.MarketConnectorServerRuntimeKind? RuntimeKind { get; set; }

        /// <summary>
        /// 描述，可选。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketConnectorServer" /> class.
        /// </summary>
        /// <param name="name">
        /// 必填，去除首尾空白后不能为空，不允许控制字符。
        /// </param>
        /// <param name="protocol">
        /// 连接协议。
        /// </param>
        /// <param name="url">
        /// streamable_http 或 sse 必填，必须为 HTTPS URL，不能含用户信息、查询参数（包括空的 ?）或片段。stdio 不得填写。
        /// </param>
        /// <param name="command">
        /// stdio 必填，不能仅包含空白或含换行、空字符；远程协议不得填写。
        /// </param>
        /// <param name="args">
        /// 仅 stdio 可选，命令参数；远程协议不得配置。
        /// </param>
        /// <param name="env">
        /// 仅 stdio 可选，环境变量（值为字符串），不得包含凭据；远程协议不得配置。
        /// </param>
        /// <param name="enabled">
        /// 可选，默认 true。<br/>
        /// Default Value: true
        /// </param>
        /// <param name="runtimeKind">
        /// 可选，仅支持 client_direct，默认 client_direct。<br/>
        /// Default Value: client_direct
        /// </param>
        /// <param name="description">
        /// 描述，可选。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MarketConnectorServer(
            string name,
            global::Qoder.Admin.MarketConnectorServerProtocol protocol,
            string? url,
            string? command,
            global::System.Collections.Generic.IList<string>? args,
            global::System.Collections.Generic.Dictionary<string, string>? env,
            bool? enabled,
            global::Qoder.Admin.MarketConnectorServerRuntimeKind? runtimeKind,
            string? description)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Protocol = protocol;
            this.Url = url;
            this.Command = command;
            this.Args = args;
            this.Env = env;
            this.Enabled = enabled;
            this.RuntimeKind = runtimeKind;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MarketConnectorServer" /> class.
        /// </summary>
        public MarketConnectorServer()
        {
        }

    }
}