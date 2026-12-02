
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ObservabilityClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_QueryObservabilityMetricTrendSecurityRequirement0 =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement
            {
                Authorizations = new global::WorkBuddy.Admin.EndPointAuthorizationRequirement[]
                {                    new global::WorkBuddy.Admin.EndPointAuthorizationRequirement
                    {
                        Type = "Http",
                        SchemeId = "BearerAuth",
                        Location = "Header",
                        Name = "Bearer",
                        FriendlyName = "Bearer",
                    },
                },
            };
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_QueryObservabilityMetricTrendSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_QueryObservabilityMetricTrendSecurityRequirement0,
            };
        partial void PrepareQueryObservabilityMetricTrendArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request);
        partial void PrepareQueryObservabilityMetricTrendRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request);
        partial void ProcessQueryObservabilityMetricTrendResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessQueryObservabilityMetricTrendResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>> QueryObservabilityMetricTrendAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await QueryObservabilityMetricTrendAsResponseAsync(
                enterpriseId: enterpriseId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>>> QueryObservabilityMetricTrendAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareQueryObservabilityMetricTrendArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_QueryObservabilityMetricTrendSecurityRequirements,
                operationName: "QueryObservabilityMetricTrendAsync");

            using var __timeoutCancellationTokenSource = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateTimeoutCancellationTokenSource(
                clientOptions: Options,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken);
            var __effectiveCancellationToken = __timeoutCancellationTokenSource?.Token ?? cancellationToken;
            var __effectiveReadResponseAsString = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetReadResponseAsString(
                clientOptions: Options,
                requestOptions: requestOptions,
                fallbackValue: ReadResponseAsString);
            var __maxAttempts = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetMaxAttempts(
                clientOptions: Options,
                requestOptions: requestOptions,
                supportsRetry: true);

            global::System.Net.Http.HttpRequestMessage __CreateHttpRequest()
            {

                            var __pathBuilder = new global::WorkBuddy.Admin.PathBuilder(
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/observability/metric-trend/query",
                                baseUri: HttpClient.BaseAddress);
                            var __path = __pathBuilder.ToString();
                __path = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.AppendQueryParameters(
                    path: __path,
                    clientParameters: Options.QueryParameters,
                    requestParameters: requestOptions?.QueryParameters);
                var __httpRequest = new global::System.Net.Http.HttpRequestMessage(
                    method: global::System.Net.Http.HttpMethod.Post,
                    requestUri: new global::System.Uri(__path, global::System.UriKind.RelativeOrAbsolute));
#if NET6_0_OR_GREATER
                __httpRequest.Version = global::System.Net.HttpVersion.Version11;
                __httpRequest.VersionPolicy = global::System.Net.Http.HttpVersionPolicy.RequestVersionOrHigher;
#endif

            foreach (var __authorization in __authorizations)
            {
                if (__authorization.Type == "Http" ||
                    __authorization.Type == "OAuth2" ||
                    __authorization.Type == "OpenIdConnect")
                {
                    __httpRequest.Headers.Authorization = new global::System.Net.Http.Headers.AuthenticationHeaderValue(
                        scheme: __authorization.Name,
                        parameter: __authorization.Value);
                }
                else if (__authorization.Type == "ApiKey" &&
                         __authorization.Location == "Header")
                {
                    __httpRequest.Headers.Add(__authorization.Name, __authorization.Value);
                }
            }
                            var __httpRequestContentBody = request.ToJson(JsonSerializerContext);
                            var __httpRequestContent = new global::System.Net.Http.StringContent(
                                content: __httpRequestContentBody,
                                encoding: global::System.Text.Encoding.UTF8,
                                mediaType: "application/json");
                            __httpRequest.Content = __httpRequestContent;
                global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ApplyHeaders(
                    request: __httpRequest,
                    clientHeaders: Options.Headers,
                    requestHeaders: requestOptions?.Headers);

                PrepareRequest(
                    client: HttpClient,
                    request: __httpRequest);
                PrepareQueryObservabilityMetricTrendRequest(
                    httpClient: HttpClient,
                    httpRequestMessage: __httpRequest,
                    enterpriseId: enterpriseId!,
                    request: request);

                return __httpRequest;
            }

            global::System.Net.Http.HttpRequestMessage? __httpRequest = null;
            global::System.Net.Http.HttpResponseMessage? __response = null;
            var __attemptNumber = 0;
            try
            {
                for (var __attempt = 1; __attempt <= __maxAttempts; __attempt++)
                {
                    __attemptNumber = __attempt;
                    __httpRequest = __CreateHttpRequest();
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnBeforeRequestAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityMetricTrend",
                                methodName: "QueryObservabilityMetricTrendAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/metric-trend/query\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: null,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                    try
                    {
                        __response = await HttpClient.SendAsync(
                request: __httpRequest,
                completionOption: global::System.Net.Http.HttpCompletionOption.ResponseContentRead,
                cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                    }
                    catch (global::System.Net.Http.HttpRequestException __exception)
                    {
                        var __retryDelay = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: null,
                            attempt: __attempt);
                        var __willRetry = __attempt < __maxAttempts && !__effectiveCancellationToken.IsCancellationRequested;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityMetricTrend",
                                methodName: "QueryObservabilityMetricTrendAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/metric-trend/query\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: null,
                                exception: __exception,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: __willRetry,
                                retryDelay: __willRetry ? __retryDelay : (global::System.TimeSpan?)null,
                                retryReason: "exception",
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        if (!__willRetry)
                        {
                            throw;
                        }

                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    if (__response != null &&
                        __attempt < __maxAttempts &&
                        global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.ShouldRetryStatusCode(__response.StatusCode))
                    {
                        var __retryDelay = global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.GetRetryDelay(
                            clientOptions: Options,
                            requestOptions: requestOptions,
                            response: __response,
                            attempt: __attempt);
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityMetricTrend",
                                methodName: "QueryObservabilityMetricTrendAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/metric-trend/query\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attempt,
                                maxAttempts: __maxAttempts,
                                willRetry: true,
                                retryDelay: __retryDelay,
                                retryReason: "status:" + ((int)__response.StatusCode).ToString(global::System.Globalization.CultureInfo.InvariantCulture),
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                        __response.Dispose();
                        __response = null;
                        __httpRequest.Dispose();
                        __httpRequest = null;
                        await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.DelayBeforeRetryAsync(
                            retryDelay: __retryDelay,
                            cancellationToken: __effectiveCancellationToken).ConfigureAwait(false);
                        continue;
                    }

                    break;
                }

                if (__response == null)
                {
                    throw new global::System.InvalidOperationException("No response received.");
                }

                using (__response)
                {

                ProcessResponse(
                    client: HttpClient,
                    response: __response);
                ProcessQueryObservabilityMetricTrendResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityMetricTrend",
                                methodName: "QueryObservabilityMetricTrendAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/metric-trend/query\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                else
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterErrorAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityMetricTrend",
                                methodName: "QueryObservabilityMetricTrendAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/metric-trend/query\"",
                                httpMethod: "POST",
                                baseUri: BaseUri,
                                request: __httpRequest!,
                                response: __response,
                                exception: null,
                                clientOptions: Options,
                                requestOptions: requestOptions,
                                attempt: __attemptNumber,
                                maxAttempts: __maxAttempts,
                                willRetry: false,
                                retryDelay: null,
                                retryReason: global::System.String.Empty,
                                cancellationToken: __effectiveCancellationToken)).ConfigureAwait(false);
                }
                            // 参数错误（时间范围缺失、非法、超出近 30 天或单次跨度超过 7 天、metrics 缺失、groupBy 不支持、filters 超限或键值非法 / 使用 user.id 等）
                            if ((int)__response.StatusCode == 400)
                            {
                                string? __content_400 = null;
                                global::System.Exception? __exception_400 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_400 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_400 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_400 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_400 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_400, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_400 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_400 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_400,
                                    responseBody: __content_400,
                                    responseObject: __value_400,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }
                            // 无权限（个人账号不支持可观测能力）
                            if ((int)__response.StatusCode == 403)
                            {
                                string? __content_403 = null;
                                global::System.Exception? __exception_403 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_403 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_403 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_403 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_403 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_403, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_403 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_403 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_403,
                                    responseBody: __content_403,
                                    responseObject: __value_403,
                                    responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                        __response.Headers,
                                        h => h.Key,
                                        h => h.Value));
                            }

                            if (__effectiveReadResponseAsString)
                            {
                                var __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                    __effectiveCancellationToken
                #endif
                                ).ConfigureAwait(false);

                                ProcessResponseContent(
                                    client: HttpClient,
                                    response: __response,
                                    content: ref __content);
                                ProcessQueryObservabilityMetricTrendResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::WorkBuddy.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    throw global::WorkBuddy.Admin.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content ?? __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }
                            else
                            {
                                try
                                {
                                    __response.EnsureSuccessStatusCode();
                                    using var __content = await __response.Content.ReadAsStreamAsync(
                #if NET5_0_OR_GREATER
                                        __effectiveCancellationToken
                #endif
                                    ).ConfigureAwait(false);

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>>(
                                        statusCode: __response.StatusCode,
                                        headers: global::WorkBuddy.Admin.AutoSDKHttpResponse.CreateHeaders(__response),
                                        requestUri: __response.RequestMessage?.RequestUri,
                                        body: __value);
                                }
                                catch (global::System.Exception __ex)
                                {
                                    string? __content = null;
                                    try
                                    {
                                        __content = await __response.Content.ReadAsStringAsync(
                #if NET5_0_OR_GREATER
                                            __effectiveCancellationToken
                #endif
                                        ).ConfigureAwait(false);
                                    }
                                    catch (global::System.Exception)
                                    {
                                    }

                                    throw global::WorkBuddy.Admin.ApiException.Create(
                                        statusCode: __response.StatusCode,
                                        message: __content ?? __response.ReasonPhrase ?? string.Empty,
                                        innerException: __ex,
                                        responseBody: __content,
                                        responseHeaders: global::System.Linq.Enumerable.ToDictionary(
                                            __response.Headers,
                                            h => h.Key,
                                            h => h.Value));
                                }
                            }

                }
            }
            finally
            {
                __httpRequest?.Dispose();
            }
        }
        /// <summary>
        /// 查询指标时序<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 查询指标的窗口时序曲线（已按请求粒度分桶、负样本已清洗），与管理后台<br/>
        /// 「实时监控」趋势图口径一致。支持 `groupBy` 分组多序列。<br/>
        /// 时间窗必填（Unix 秒），可查询近 30 天内数据，单次跨度不超过 7 天。指标名白名单同「查询指标汇总」。<br/>
        /// **分组维度**（`groupBy`，可选，缺省为单序列）：`tapm.instance.key`、<br/>
        /// `genai.request.model`、`genai.response.model`、`gen_ai.tool.name`、<br/>
        /// `gen_ai.agent.name`；其他取值返回 400。`department` 维度**不支持**（依赖组织架构，<br/>
        /// 应用身份无该语义）。AI 请求级指标（`genai_request_count` / `genai_request_error_rate`）<br/>
        /// 按 `genai.response.model` 分组时，服务端自动改写为 `genai.request.model`。<br/>
        /// **自定义过滤**（`filters`，最多 10 条，多条之间 AND）：<br/>
        /// - `key` 取值：`gen_ai.agent.name`、`gen_ai.tool.name`、`genai.response.model`、<br/>
        ///   `min_start_time_expr`（会话首次开始时间，`value` 为 Unix 秒）；<br/>
        ///   `user.id` **不支持**（应用身份无用户维度剪裁语义，传入返回 400）；<br/>
        /// - `op` 取值：`=`、`in`（`value` 逗号分隔多值）、`&gt;=`、`&lt;=`；<br/>
        /// - `value` 必填。<br/>
        /// `granularity` 缺省 `auto`（≤2 天→5 分钟，≤7 天→1 小时，&gt;7 天→1 天），响应<br/>
        /// `bucketSeconds` 回传实际粒度。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="metrics">
        /// 指标名列表（白名单同「查询指标汇总」）<br/>
        /// Example: [model_request_count]
        /// </param>
        /// <param name="groupBy">
        /// 分组维度（缺省为单序列；不支持 department）<br/>
        /// Example: genai.response.model
        /// </param>
        /// <param name="granularity">
        /// 分桶粒度（非法值按 auto 处理）<br/>
        /// Default Value: auto<br/>
        /// Example: auto
        /// </param>
        /// <param name="filters">
        /// 自定义过滤条件（key / op 白名单校验，见接口说明）
        /// </param>
        /// <param name="productScene">
        /// 业务场景精确匹配<br/>
        /// Example: coding
        /// </param>
        /// <param name="agentScene">
        /// 应用名称精确匹配<br/>
        /// Example: workbuddy
        /// </param>
        /// <param name="taskScene">
        /// 任务场景精确匹配<br/>
        /// Example: chat
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityMetricTrendResponse2>> QueryObservabilityMetricTrendAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestRange range,
            global::System.Collections.Generic.IList<string> metrics,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGroupBy? groupBy = default,
            global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestGranularity? granularity = default,
            global::System.Collections.Generic.IList<global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequestFilter>? filters = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.QueryObservabilityMetricTrendRequest
            {
                Range = range,
                Metrics = metrics,
                GroupBy = groupBy,
                Granularity = granularity,
                Filters = filters,
                ProductScene = productScene,
                AgentScene = agentScene,
                TaskScene = taskScene,
            };

            return await QueryObservabilityMetricTrendAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}