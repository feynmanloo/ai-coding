#nullable enable

namespace WorkBuddy.Admin
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// 新增自定义模型<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 创建自定义模型。创建前会通过 copilot 推理接口对传入的 baseUrl/apiKey 做连通性测试，<br/>
        /// 测试失败会直接返回错误，不会落库。Scope=specified 时会同步写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>> CreateCustomModelAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateCustomModelRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 新增自定义模型<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 创建自定义模型。创建前会通过 copilot 推理接口对传入的 baseUrl/apiKey 做连通性测试，<br/>
        /// 测试失败会直接返回错误，不会落库。Scope=specified 时会同步写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>>> CreateCustomModelAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.CreateCustomModelRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// 新增自定义模型<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.0.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.0.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | v5.0.0 起支持 | 私有化域名 |<br/>
        /// 创建自定义模型。创建前会通过 copilot 推理接口对传入的 baseUrl/apiKey 做连通性测试，<br/>
        /// 测试失败会直接返回错误，不会落库。Scope=specified 时会同步写入白名单。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="displayName">
        /// 展示名称，1~100 字符<br/>
        /// Example: My GPT-4
        /// </param>
        /// <param name="provider">
        /// 模型厂商（如 openai / azure / other）<br/>
        /// Example: openai
        /// </param>
        /// <param name="baseUrl">
        /// 推理服务基地址<br/>
        /// Example: https://api.openai.com/v1
        /// </param>
        /// <param name="apiKey">
        /// 模型访问凭据（明文传入，服务端持久化）<br/>
        /// Example: sk-xxxxxxxxxxxxxxxx
        /// </param>
        /// <param name="modelName">
        /// 供应商原始模型标识<br/>
        /// Example: gpt-4o
        /// </param>
        /// <param name="contextLength">
        /// 输入上下文长度<br/>
        /// Example: 128000
        /// </param>
        /// <param name="supportsImages">
        /// 该模型是否支持图片输入（多模态），缺省 false<br/>
        /// Example: false
        /// </param>
        /// <param name="enabled">
        /// 是否立即启用<br/>
        /// Example: true
        /// </param>
        /// <param name="scope">
        /// 可见范围<br/>
        /// Example: all
        /// </param>
        /// <param name="userIds">
        /// 可见用户 UUID 列表（Scope=specified 时生效）
        /// </param>
        /// <param name="groupIds">
        /// 可见部门 ID 列表（Scope=specified 时生效）
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.CreateCustomModelResponse2>> CreateCustomModelAsync(
            string enterpriseId,
            string displayName,
            string provider,
            string baseUrl,
            string apiKey,
            string modelName,
            global::WorkBuddy.Admin.CreateCustomModelRequestScope scope,
            int? contextLength = default,
            bool? supportsImages = default,
            bool? enabled = default,
            global::System.Collections.Generic.IList<string>? userIds = default,
            global::System.Collections.Generic.IList<string>? groupIds = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}