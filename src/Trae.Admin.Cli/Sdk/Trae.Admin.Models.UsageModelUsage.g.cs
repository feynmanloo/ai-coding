
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 按模型汇总的用量信息。
    /// </summary>
    public sealed partial class UsageModelUsage
    {
        /// <summary>
        /// 产生用量的模型的展示名，取值随模型配置变化。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_name")]
        public string? ModelName { get; set; }

        /// <summary>
        /// 产生用量的模型功能类型：<br/>
        /// - `Chat`：AI 问答<br/>
        /// - `CUE`：代码补全
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageModelTypeJsonConverter))]
        public global::Trae.Admin.UsageModelType? ModelType { get; set; }

        /// <summary>
        /// 模型来源：<br/>
        /// - `Trae`：TRAE 内置模型<br/>
        /// - `Custom`：企业自定义模型
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageModelSourceJsonConverter))]
        public global::Trae.Admin.UsageModelSource? ModelSource { get; set; }

        /// <summary>
        /// Token 用量汇总信息。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Trae.Admin.UsageTokenSummary? Usage { get; set; }

        /// <summary>
        /// 折算后的实际扣费金额。仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段返回 `0.000000`。<br/>
        /// 金额均为十进制字符串，固定保留 6 位小数，例如 `1.500000`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount")]
        public global::Trae.Admin.UsageAmount? Amount { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageModelUsage" /> class.
        /// </summary>
        /// <param name="modelName">
        /// 产生用量的模型的展示名，取值随模型配置变化。
        /// </param>
        /// <param name="modelType">
        /// 产生用量的模型功能类型：<br/>
        /// - `Chat`：AI 问答<br/>
        /// - `CUE`：代码补全
        /// </param>
        /// <param name="modelSource">
        /// 模型来源：<br/>
        /// - `Trae`：TRAE 内置模型<br/>
        /// - `Custom`：企业自定义模型
        /// </param>
        /// <param name="usage">
        /// Token 用量汇总信息。
        /// </param>
        /// <param name="amount">
        /// 折算后的实际扣费金额。仅统计 TRAE 内置模型的金额；企业自定义模型的金额字段返回 `0.000000`。<br/>
        /// 金额均为十进制字符串，固定保留 6 位小数，例如 `1.500000`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageModelUsage(
            string? modelName,
            global::Trae.Admin.UsageModelType? modelType,
            global::Trae.Admin.UsageModelSource? modelSource,
            global::Trae.Admin.UsageTokenSummary? usage,
            global::Trae.Admin.UsageAmount? amount)
        {
            this.ModelName = modelName;
            this.ModelType = modelType;
            this.ModelSource = modelSource;
            this.Usage = usage;
            this.Amount = amount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageModelUsage" /> class.
        /// </summary>
        public UsageModelUsage()
        {
        }

    }
}