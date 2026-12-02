
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ObservabilityClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_GetObservabilityTraceDetailSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_GetObservabilityTraceDetailSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_GetObservabilityTraceDetailSecurityRequirement0,
            };
        partial void PrepareGetObservabilityTraceDetailArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request);
        partial void PrepareGetObservabilityTraceDetailRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request);
        partial void ProcessGetObservabilityTraceDetailResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessGetObservabilityTraceDetailResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>> GetObservabilityTraceDetailAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await GetObservabilityTraceDetailAsResponseAsync(
                enterpriseId: enterpriseId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>>> GetObservabilityTraceDetailAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareGetObservabilityTraceDetailArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_GetObservabilityTraceDetailSecurityRequirements,
                operationName: "GetObservabilityTraceDetailAsync");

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
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/observability/traces/detail",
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
                PrepareGetObservabilityTraceDetailRequest(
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
                                operationId: "GetObservabilityTraceDetail",
                                methodName: "GetObservabilityTraceDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/detail\"",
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
                                operationId: "GetObservabilityTraceDetail",
                                methodName: "GetObservabilityTraceDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/detail\"",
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
                                operationId: "GetObservabilityTraceDetail",
                                methodName: "GetObservabilityTraceDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/detail\"",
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
                ProcessGetObservabilityTraceDetailResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "GetObservabilityTraceDetail",
                                methodName: "GetObservabilityTraceDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/detail\"",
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
                                operationId: "GetObservabilityTraceDetail",
                                methodName: "GetObservabilityTraceDetailAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/detail\"",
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
                            // 参数错误（traceId 缺失、为空或超过 128 字符）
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
                            // 无权限（个人账号不支持可观测能力；`14193` 会话追踪未确认开启；`14194` 会话追踪已关闭）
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
                            // Trace 不存在（含已超出数据保留期、发起人被屏蔽），或未配置 APM 数据源
                            if ((int)__response.StatusCode == 404)
                            {
                                string? __content_404 = null;
                                global::System.Exception? __exception_404 = null;
                                global::WorkBuddy.Admin.CommonResponse? __value_404 = null;
                                try
                                {
                                    if (__effectiveReadResponseAsString)
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);
                                        __value_404 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                    else
                                    {
                                        __content_404 = await __response.Content.ReadAsStringAsync(__effectiveCancellationToken).ConfigureAwait(false);

                                        __value_404 = global::WorkBuddy.Admin.CommonResponse.FromJson(__content_404, JsonSerializerContext);
                                    }
                                }
                                catch (global::System.Exception __ex)
                                {
                                    __exception_404 = __ex;
                                }


                                throw global::WorkBuddy.Admin.ApiException<global::WorkBuddy.Admin.CommonResponse>.Create(
                                    statusCode: __response.StatusCode,
                                    message: __content_404 ?? __response.ReasonPhrase ?? string.Empty,
                                    innerException: __exception_404,
                                    responseBody: __content_404,
                                    responseObject: __value_404,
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
                                ProcessGetObservabilityTraceDetailResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>>(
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

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>>(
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
        /// 查询对话 Trace 详情<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 按 Trace ID 查询单条对话的完整 span 树（与管理后台「会话追踪 → 详情」的树 /<br/>
        /// 甘特 / 流程图 / 面板四视图同源）。`traceId` 可从「查询对话 Trace 列表」获取。<br/>
        /// span 之间的父子关系由 `parentSpanId` 表达，布局由调用方自行推导。<br/>
        /// **查询时间窗**（`range`，可选）：<br/>
        /// - 传入时 `range.start` / `range.end` 须成对出现，Unix 秒；校验口径与「查询对话<br/>
        ///   Trace 列表」相同：`range.start` 不得早于当前时间前 30 天，跨度不超过 7 天，`end`<br/>
        ///   不得晚于当前时间（均容忍 5 分钟偏差）；<br/>
        /// - **推荐按该 Trace 自身时间窗传入**：从「查询对话 Trace 列表」该行取 `startTimeMs`<br/>
        ///   （开始，Unix 毫秒）与 `durationMs`（耗时，毫秒），`range.start` = 开始 − 1 小时，<br/>
        ///   `range.end` = min(开始 + 耗时 + 1 小时, 当前时间)，换算为 Unix 秒；同一 `traceId`<br/>
        ///   在列表中有多行（多轮对话）时，取最早开始到最晚结束。外扩 1 小时覆盖同一 Trace<br/>
        ///   后续根 span 与时钟偏差；<br/>
        /// - 时间窗越宽查询越慢，跨度过大（如直接透传 7 天的列表筛选窗）可能导致详情查询<br/>
        ///   失败，建议单次跨度控制在 24 小时内；<br/>
        /// - **不传时默认查询近 7 天**（`[当前时间 − 7 天, 当前时间]`），与跨度过大同样<br/>
        ///   可能查询失败，不建议依赖；不传时**开始时间早于 7 天前的 Trace 将返回 404**（与<br/>
        ///   Trace 不存在同形态）。查询 7 天前（30 天内）的 Trace **必须传入时间窗**：先通过<br/>
        ///   「查询对话 Trace 列表」获取该 Trace 的 `startTimeMs` / `durationMs`，再按上述方式推算。<br/>
        /// **前置条件**：同「查询对话 Trace 列表」（需已确认开启会话追踪）。Trace 发起人<br/>
        /// 在「屏蔽敏感部门/成员」名单内（或 Trace 未上报发起人）时，返回 404，与 Trace<br/>
        /// 不存在同形态。<br/>
        /// **数据可见性**（与管理后台详情页同口径）<br/>
        /// - 返回 span 树全量字段，含对话内容（`payloads`）与 span 属性（`attributes`）；<br/>
        /// - `payloads` 为 span 上报的原始内容：未超长的字段即为完整内容；超长字段为<br/>
        ///   截断内容，此时 `fields` 非空（列出被截断的来源字段）。OpenAPI 不提供<br/>
        ///   超长原文的全文加载。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="traceId">
        /// Trace ID（去除首尾空白后不能为空，最长 128 字符）<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="range">
        /// 查询时间窗（可选，近 30 天内、跨度不超过 7 天）。推荐由列表行 startTimeMs / durationMs 推算（开始 − 1 小时 ~ 开始 + 耗时 + 1 小时）；不传默认近 7 天，此时开始时间早于 7 天前的 Trace 返回 404，查询 7 天前的 Trace 须传入
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.GetObservabilityTraceDetailResponse2>> GetObservabilityTraceDetailAsync(
            string enterpriseId,
            string traceId,
            global::WorkBuddy.Admin.GetObservabilityTraceDetailRequestRange? range = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.GetObservabilityTraceDetailRequest
            {
                TraceId = traceId,
                Range = range,
            };

            return await GetObservabilityTraceDetailAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}