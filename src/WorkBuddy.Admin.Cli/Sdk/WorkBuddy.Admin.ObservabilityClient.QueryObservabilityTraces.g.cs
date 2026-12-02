
#nullable enable

namespace WorkBuddy.Admin
{
    public partial class ObservabilityClient
    {


        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement s_QueryObservabilityTracesSecurityRequirement0 =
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
        private static readonly global::WorkBuddy.Admin.EndPointSecurityRequirement[] s_QueryObservabilityTracesSecurityRequirements =
            new global::WorkBuddy.Admin.EndPointSecurityRequirement[]
            {                s_QueryObservabilityTracesSecurityRequirement0,
            };
        partial void PrepareQueryObservabilityTracesArguments(
            global::System.Net.Http.HttpClient httpClient,
            ref string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request);
        partial void PrepareQueryObservabilityTracesRequest(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpRequestMessage httpRequestMessage,
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request);
        partial void ProcessQueryObservabilityTracesResponse(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage);

        partial void ProcessQueryObservabilityTracesResponseContent(
            global::System.Net.Http.HttpClient httpClient,
            global::System.Net.Http.HttpResponseMessage httpResponseMessage,
            ref string content);

        /// <summary>
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>> QueryObservabilityTracesAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __response = await QueryObservabilityTracesAsResponseAsync(
                enterpriseId: enterpriseId,

                request: request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken
            ).ConfigureAwait(false);

            return __response.Body;
        }
        /// <summary>
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::WorkBuddy.Admin.ApiException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>>> QueryObservabilityTracesAsResponseAsync(
            string enterpriseId,

            global::WorkBuddy.Admin.QueryObservabilityTracesRequest request,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            request = request ?? throw new global::System.ArgumentNullException(nameof(request));

            PrepareArguments(
                client: HttpClient);
            PrepareQueryObservabilityTracesArguments(
                httpClient: HttpClient,
                enterpriseId: ref enterpriseId,
                request: request);


            var __authorizations = global::WorkBuddy.Admin.EndPointSecurityResolver.ResolveAuthorizations(
                availableAuthorizations: Authorizations,
                securityRequirements: s_QueryObservabilityTracesSecurityRequirements,
                operationName: "QueryObservabilityTracesAsync");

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
                                path: $"/enterprises/{(global::AdminCli.Core.Http.PathSegment.Escape(enterpriseId))}/openapi/observability/traces/query",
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
                PrepareQueryObservabilityTracesRequest(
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
                                operationId: "QueryObservabilityTraces",
                                methodName: "QueryObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/query\"",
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
                                operationId: "QueryObservabilityTraces",
                                methodName: "QueryObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/query\"",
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
                                operationId: "QueryObservabilityTraces",
                                methodName: "QueryObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/query\"",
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
                ProcessQueryObservabilityTracesResponse(
                    httpClient: HttpClient,
                    httpResponseMessage: __response);
                if (__response.IsSuccessStatusCode)
                {
                    await global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.OnAfterSuccessAsync(
                            clientOptions: Options,
                            context: global::WorkBuddy.Admin.AutoSDKRequestOptionsSupport.CreateHookContext(
                                operationId: "QueryObservabilityTraces",
                                methodName: "QueryObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/query\"",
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
                                operationId: "QueryObservabilityTraces",
                                methodName: "QueryObservabilityTracesAsync",
                                pathTemplate: "$\"/enterprises/{enterpriseId}/openapi/observability/traces/query\"",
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
                            // 参数错误（时间范围缺失、非法、超出近 30 天或单次跨度超过 7 天、分页越界、游标非法、tags 格式非法、内容脱敏开启时传入内容检索条件等）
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
                            // 未配置 APM 数据源（私有化环境预期降级）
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
                                ProcessQueryObservabilityTracesResponseContent(
                                    httpClient: HttpClient,
                                    httpResponseMessage: __response,
                                    content: ref __content);

                                try
                                {
                                    __response.EnsureSuccessStatusCode();

                                    var __value = global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>.FromJson(__content, JsonSerializerContext) ??
                                        throw new global::System.InvalidOperationException($"Response deserialization failed for \"{__content}\" ");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>>(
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

                                    var __value = await global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>.FromJsonStreamAsync(__content, JsonSerializerContext).ConfigureAwait(false) ??
                                        throw new global::System.InvalidOperationException("Response deserialization failed.");
                                    return new global::WorkBuddy.Admin.AutoSDKHttpResponse<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>>(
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
        /// 查询对话 Trace 列表<br/>
        /// **适用版本**<br/>
        /// | 企业类型 | 版本支持 | 域名 |<br/>
        /// |---|---|---|<br/>
        /// | SAAS 旗舰版 | v5.20.0 起支持 | https://api.copilot.tencent.com |<br/>
        /// | VPC 专享版 | v5.20.0 起支持 | {enterpriseId}.copilot.qq.com |<br/>
        /// | 私有化 | 不支持 | — |<br/>
        /// &gt; 私有化部署未适配本域接口：未配置 APM 数据源时返回 404，属预期降级。<br/>
        /// 分页查询企业内的对话 Trace 明细，与管理后台「可观测中心 → 会话追踪」列表口径一致<br/>
        /// （输入 / 输出为 120 字符截断摘要；排序固定按开始时间倒序）。<br/>
        /// **前置条件**：企业超管需已在管理后台确认开启会话追踪，否则返回 403<br/>
        /// （`14193` 未确认开启 / `14194` 已关闭）。「屏蔽敏感部门/成员」名单内成员的<br/>
        /// Trace 不会出现在结果中。<br/>
        /// **数据可见性**：列表为摘要口径，`input` / `output` 为 120 字符截断摘要；<br/>
        /// 对话内容与 span 明细见「查询对话 Trace 详情」。<br/>
        /// **入参约定**<br/>
        /// - `range.start` / `range.end` 必填，Unix 秒；**可查询近 30 天内数据**（`range.start`<br/>
        ///   不得早于当前时间前 30 天），**单次跨度不超过 7 天**，`end` 不得晚于当前时间（均容忍<br/>
        ///   5 分钟偏差）。查询 7 天前的数据时，按 7 天以内的时间窗分段查询；<br/>
        /// - `pageSize` 缺省 20，**上限 50**。分页支持两种方式：<br/>
        ///   - **游标分页（推荐）**：首次请求不传 `cursor`，之后把上一页响应的 `nextCursor`<br/>
        ///     作为 `cursor` 传入取下一页，`nextCursor` 为空表示没有更多数据。游标分页不限<br/>
        ///     总条数（无 10000 深度上限），传 `cursor` 时 `page` 被忽略；翻页期间请保持其余<br/>
        ///     查询条件（含 `range`）不变；<br/>
        ///   - **页码分页**：`page` 缺省 1，`page*pageSize` 上限 10000；<br/>
        /// - 游标翻页时若总数统计临时失败，`total` 返回 0，请沿用首页返回的 `total`；<br/>
        /// - `durationMinMs` / `durationMaxMs` 为耗时区间（毫秒），`min` 不得大于 `max`；<br/>
        /// - 应用身份无部门数据范围语义，部门类筛选参数不开放。<br/>
        /// 单条 Trace 的 span 树明细请使用「查询对话 Trace 详情」接口。
        /// </summary>
        /// <param name="enterpriseId">
        /// Example: 1234567890
        /// </param>
        /// <param name="range"></param>
        /// <param name="cursor">
        /// 游标：上一页响应的 nextCursor；首次请求不传。传入时忽略 page，不受 10000 深度上限约束<br/>
        /// Example: ZGVzYzoxNzU1MDYyNDAwOjdkNGJkNDk1OmExYjJjM2Q0
        /// </param>
        /// <param name="page">
        /// 页码（从 1 开始；传 cursor 时忽略）<br/>
        /// Default Value: 1<br/>
        /// Example: 1
        /// </param>
        /// <param name="pageSize">
        /// 每页大小，最大 50<br/>
        /// Default Value: 20<br/>
        /// Example: 20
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
        /// <param name="traceId">
        /// Trace ID 精确匹配<br/>
        /// Example: 7d4bd495c4c1406296a2
        /// </param>
        /// <param name="sessionId">
        /// 会话 ID 精确匹配<br/>
        /// Example: conv-abc123
        /// </param>
        /// <param name="userId">
        /// 用户 ID 精确匹配<br/>
        /// Example: 8c3f1c1a-9c5d-4e0a-9f7a-1e1f2d3a4b5c
        /// </param>
        /// <param name="oneidAliasId">
        /// OneID alias ID（控制台「用户ID」）。与 userId 互斥。纯空白视为未传，不触发互斥。已不是本企业成员的也算未命中。命中后按 WorkBuddy userId 筛选，出参 userId 为 WB 用户 UUID。未命中返回空结果并带 invalidOneidAliasIds。企业未接入 OneID 返回业务码 10118。<br/>
        /// Example: 2e9ab64edad74b8caa31fa5272d7ab67
        /// </param>
        /// <param name="durationMinMs">
        /// 耗时下界（毫秒）<br/>
        /// Example: 1000
        /// </param>
        /// <param name="durationMaxMs">
        /// 耗时上界（毫秒）<br/>
        /// Example: 60000
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        public async global::System.Threading.Tasks.Task<global::WorkBuddy.Admin.AllOf<global::WorkBuddy.Admin.CommonResponse, global::WorkBuddy.Admin.QueryObservabilityTracesResponse2>> QueryObservabilityTracesAsync(
            string enterpriseId,
            global::WorkBuddy.Admin.QueryObservabilityTracesRequestRange range,
            string? cursor = default,
            int? page = default,
            int? pageSize = default,
            string? productScene = default,
            string? agentScene = default,
            string? taskScene = default,
            string? traceId = default,
            string? sessionId = default,
            string? userId = default,
            string? oneidAliasId = default,
            long? durationMinMs = default,
            long? durationMaxMs = default,
            global::WorkBuddy.Admin.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default)
        {
            var __request = new global::WorkBuddy.Admin.QueryObservabilityTracesRequest
            {
                Range = range,
                Cursor = cursor,
                Page = page,
                PageSize = pageSize,
                ProductScene = productScene,
                AgentScene = agentScene,
                TaskScene = taskScene,
                TraceId = traceId,
                SessionId = sessionId,
                UserId = userId,
                OneidAliasId = oneidAliasId,
                DurationMinMs = durationMinMs,
                DurationMaxMs = durationMaxMs,
            };

            return await QueryObservabilityTracesAsync(
                enterpriseId: enterpriseId,
                request: __request,
                requestOptions: requestOptions,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}