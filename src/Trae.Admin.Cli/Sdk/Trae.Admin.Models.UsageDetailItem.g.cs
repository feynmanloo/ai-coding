
#nullable enable

namespace Trae.Admin
{
    /// <summary>
    /// 一条模型调用用量明细（按成员或按会话聚合）。
    /// </summary>
    public sealed partial class UsageDetailItem
    {
        /// <summary>
        /// 用量记录的开始时间，Unix 秒时间戳。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_time")]
        public long? StartTime { get; set; }

        /// <summary>
        /// 成员的 ID（按会话查询时为发起该会话的成员）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        public string? UserId { get; set; }

        /// <summary>
        /// 成员的邮箱。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("email")]
        public string? Email { get; set; }

        /// <summary>
        /// 成员的账号类型：<br/>
        /// - `1`：全端账号<br/>
        /// - `2`：Work 专属账号
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("account_type")]
        public int? AccountType { get; set; }

        /// <summary>
        /// 产生用量的客户端：<br/>
        /// - `ide`：TRAE<br/>
        /// - `plugin`：TRAE Plugin<br/>
        /// - `cli`：TRAE CLI<br/>
        /// - `solo_desktop_code` / `solo_desktop_work` / `solo_desktop_design`：TraeWork 桌面版的 Code / Work / Design 模式<br/>
        /// - `solo_web_code` / `solo_web_work` / `solo_web_design`：TraeWork 网页版的 Code / Work / Design 模式<br/>
        /// - `solo_mobile_code` / `solo_mobile_work`：TRAE 移动端的 Code / Work 模式
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("client")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageDetailItemClientJsonConverter))]
        public global::Trae.Admin.UsageDetailItemClient? Client { get; set; }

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
        /// 产生用量的会话的 ID。无会话信息时返回空字符串。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("session_id")]
        public string? SessionId { get; set; }

        /// <summary>
        /// Token 用量明细。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("usage")]
        public global::Trae.Admin.UsageTokenDetail? Usage { get; set; }

        /// <summary>
        /// 折算后的实际扣费金额，十进制字符串，固定保留 6 位小数（如 `1.500000`）。<br/>
        /// 仅统计 TRAE 内置模型；企业自定义模型返回 `-`。<br/>
        /// Example: 1.250000
        /// </summary>
        /// <example>1.250000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_cost")]
        public string? TotalCost { get; set; }

        /// <summary>
        /// 扣费金额的币种：<br/>
        /// - `CNY`：人民币<br/>
        /// - `USD`：美金
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_cost_currency")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageCurrencyJsonConverter))]
        public global::Trae.Admin.UsageCurrency? TotalCostCurrency { get; set; }

        /// <summary>
        /// Token 或金额的消耗来源：<br/>
        /// - `basic`：基础会话额度<br/>
        /// - `pay_go`：按量计费（包含加量包）<br/>
        /// - `mixed`：基础会话额度和按量计费混合消耗<br/>
        /// - `enterprise_builtin`：企业自定义模型
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consumption_source")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageDetailItemConsumptionSourceJsonConverter))]
        public global::Trae.Admin.UsageDetailItemConsumptionSource? ConsumptionSource { get; set; }

        /// <summary>
        /// 聚合后的模型调用次数（按成员接口按成员聚合，按会话接口按会话聚合）。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_call_count")]
        public long? ModelCallCount { get; set; }

        /// <summary>
        /// 产生用量的场景：<br/>
        /// - `Chat`：AI 问答<br/>
        /// - `CUE`：代码补全
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scene")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Trae.Admin.JsonConverters.UsageDetailItemSceneJsonConverter))]
        public global::Trae.Admin.UsageDetailItemScene? Scene { get; set; }

        /// <summary>
        /// 用量发生时成员的直属部门。当时无显式部门归属时归入企业根部门；无法确定归属时为 `[]`。
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("departments")]
        public global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailDepartment>? Departments { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDetailItem" /> class.
        /// </summary>
        /// <param name="startTime">
        /// 用量记录的开始时间，Unix 秒时间戳。
        /// </param>
        /// <param name="userId">
        /// 成员的 ID（按会话查询时为发起该会话的成员）。
        /// </param>
        /// <param name="email">
        /// 成员的邮箱。
        /// </param>
        /// <param name="accountType">
        /// 成员的账号类型：<br/>
        /// - `1`：全端账号<br/>
        /// - `2`：Work 专属账号
        /// </param>
        /// <param name="client">
        /// 产生用量的客户端：<br/>
        /// - `ide`：TRAE<br/>
        /// - `plugin`：TRAE Plugin<br/>
        /// - `cli`：TRAE CLI<br/>
        /// - `solo_desktop_code` / `solo_desktop_work` / `solo_desktop_design`：TraeWork 桌面版的 Code / Work / Design 模式<br/>
        /// - `solo_web_code` / `solo_web_work` / `solo_web_design`：TraeWork 网页版的 Code / Work / Design 模式<br/>
        /// - `solo_mobile_code` / `solo_mobile_work`：TRAE 移动端的 Code / Work 模式
        /// </param>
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
        /// <param name="sessionId">
        /// 产生用量的会话的 ID。无会话信息时返回空字符串。
        /// </param>
        /// <param name="usage">
        /// Token 用量明细。
        /// </param>
        /// <param name="totalCost">
        /// 折算后的实际扣费金额，十进制字符串，固定保留 6 位小数（如 `1.500000`）。<br/>
        /// 仅统计 TRAE 内置模型；企业自定义模型返回 `-`。<br/>
        /// Example: 1.250000
        /// </param>
        /// <param name="totalCostCurrency">
        /// 扣费金额的币种：<br/>
        /// - `CNY`：人民币<br/>
        /// - `USD`：美金
        /// </param>
        /// <param name="consumptionSource">
        /// Token 或金额的消耗来源：<br/>
        /// - `basic`：基础会话额度<br/>
        /// - `pay_go`：按量计费（包含加量包）<br/>
        /// - `mixed`：基础会话额度和按量计费混合消耗<br/>
        /// - `enterprise_builtin`：企业自定义模型
        /// </param>
        /// <param name="modelCallCount">
        /// 聚合后的模型调用次数（按成员接口按成员聚合，按会话接口按会话聚合）。
        /// </param>
        /// <param name="scene">
        /// 产生用量的场景：<br/>
        /// - `Chat`：AI 问答<br/>
        /// - `CUE`：代码补全
        /// </param>
        /// <param name="departments">
        /// 用量发生时成员的直属部门。当时无显式部门归属时归入企业根部门；无法确定归属时为 `[]`。
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageDetailItem(
            long? startTime,
            string? userId,
            string? email,
            int? accountType,
            global::Trae.Admin.UsageDetailItemClient? client,
            string? modelName,
            global::Trae.Admin.UsageModelType? modelType,
            global::Trae.Admin.UsageModelSource? modelSource,
            string? sessionId,
            global::Trae.Admin.UsageTokenDetail? usage,
            string? totalCost,
            global::Trae.Admin.UsageCurrency? totalCostCurrency,
            global::Trae.Admin.UsageDetailItemConsumptionSource? consumptionSource,
            long? modelCallCount,
            global::Trae.Admin.UsageDetailItemScene? scene,
            global::System.Collections.Generic.IList<global::Trae.Admin.UsageDetailDepartment>? departments)
        {
            this.StartTime = startTime;
            this.UserId = userId;
            this.Email = email;
            this.AccountType = accountType;
            this.Client = client;
            this.ModelName = modelName;
            this.ModelType = modelType;
            this.ModelSource = modelSource;
            this.SessionId = sessionId;
            this.Usage = usage;
            this.TotalCost = totalCost;
            this.TotalCostCurrency = totalCostCurrency;
            this.ConsumptionSource = consumptionSource;
            this.ModelCallCount = modelCallCount;
            this.Scene = scene;
            this.Departments = departments;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageDetailItem" /> class.
        /// </summary>
        public UsageDetailItem()
        {
        }

    }
}